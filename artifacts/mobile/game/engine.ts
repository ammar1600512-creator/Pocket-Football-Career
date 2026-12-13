export const FIELD = {
  left: 72,
  right: 1128,
  top: 44,
  bottom: 576,
};

export type TeamId = 0 | 1;
export type MatchAction = 'pass' | 'through' | 'shoot' | 'tackle' | 'switch';

export interface Footballer {
  id: string;
  team: TeamId;
  number: number;
  role: 'GK' | 'DEF' | 'MID' | 'FWD';
  x: number;
  y: number;
  homeX: number;
  homeY: number;
  stamina: number;
}

export interface MatchState {
  players: Footballer[];
  activePlayerId: string;
  ball: { x: number; y: number; vx: number; vy: number; ownerId: string | null };
  score: [number, number];
  shots: [number, number];
  possession: [number, number];
  elapsedSeconds: number;
  isOver: boolean;
  event: string;
  eventUntil: number;
}

export interface MatchInput {
  x: number;
  y: number;
  sprint: boolean;
}

const HOME_FORMATION = [
  [112, 310, 1, 'GK'],
  [258, 145, 2, 'DEF'],
  [236, 255, 4, 'DEF'],
  [236, 365, 5, 'DEF'],
  [258, 475, 3, 'DEF'],
  [438, 175, 6, 'MID'],
  [456, 310, 8, 'MID'],
  [438, 445, 7, 'MID'],
  [682, 205, 11, 'FWD'],
  [625, 310, 10, 'FWD'],
  [682, 415, 9, 'FWD'],
] as const;

function createTeam(team: TeamId): Footballer[] {
  return HOME_FORMATION.map(([baseX, baseY, number, role], index) => {
    const x = team === 0 ? baseX : 1200 - baseX;
    const id = `team-${team}-${index}`;
    return {
      id,
      team,
      number,
      role,
      x,
      y: baseY,
      homeX: x,
      homeY: baseY,
      stamina: 100,
    };
  });
}

export function createMatch(): MatchState {
  const players = [...createTeam(0), ...createTeam(1)];
  const kickoffPlayer = players.find((player) => player.team === 0 && player.number === 10);
  if (!kickoffPlayer) throw new Error('Could not initialize the home kickoff player.');
  kickoffPlayer.x = 585;
  kickoffPlayer.y = 310;
  return {
    players,
    activePlayerId: kickoffPlayer.id,
    ball: { x: kickoffPlayer.x + 15, y: kickoffPlayer.y, vx: 0, vy: 0, ownerId: kickoffPlayer.id },
    score: [0, 0],
    shots: [0, 0],
    possession: [50, 50],
    elapsedSeconds: 0,
    isOver: false,
    event: 'KICK-OFF  ·  YOU ATTACK RIGHT',
    eventUntil: 5,
  };
}

function clamp(value: number, min: number, max: number) {
  return Math.max(min, Math.min(max, value));
}

function distance(a: { x: number; y: number }, b: { x: number; y: number }) {
  return Math.hypot(a.x - b.x, a.y - b.y);
}

function moveToward(player: Footballer, targetX: number, targetY: number, maxDistance: number) {
  const dx = targetX - player.x;
  const dy = targetY - player.y;
  const length = Math.hypot(dx, dy);
  if (length < 1) return;
  const amount = Math.min(length, maxDistance);
  player.x += (dx / length) * amount;
  player.y += (dy / length) * amount;
}

function nearestPlayer(players: Footballer[], team: TeamId, point: { x: number; y: number }) {
  return players
    .filter((player) => player.team === team && player.role !== 'GK')
    .sort((a, b) => distance(a, point) - distance(b, point))[0];
}

function resetAfterGoal(state: MatchState, concedingTeam: TeamId) {
  const kickoff = state.players.find((player) => player.team === concedingTeam && player.number === 10);
  if (!kickoff) return;
  kickoff.x = concedingTeam === 0 ? 585 : 615;
  kickoff.y = 310;
  state.players.forEach((player) => {
    if (player.id === kickoff.id) return;
    player.x = player.homeX;
    player.y = player.homeY;
  });
  state.ball = { x: kickoff.x + (concedingTeam === 0 ? 15 : -15), y: 310, vx: 0, vy: 0, ownerId: kickoff.id };
  if (concedingTeam === 0) state.activePlayerId = kickoff.id;
}

function beginShot(state: MatchState, team: TeamId, aimY: number) {
  const owner = state.players.find((player) => player.id === state.ball.ownerId);
  if (!owner) return;
  const attackDirection = team === 0 ? 1 : -1;
  const targetY = clamp(state.ball.y + aimY * 100, FIELD.top + 24, FIELD.bottom - 24);
  const dy = targetY - state.ball.y;
  const length = Math.max(1, Math.hypot(500, dy));
  state.ball = {
    x: owner.x + attackDirection * 17,
    y: owner.y,
    vx: (attackDirection * 520 * 500) / length,
    vy: (520 * dy) / length,
    ownerId: null,
  };
  state.shots[team] += 1;
}

export function performAction(
  previous: MatchState,
  action: MatchAction,
  input: MatchInput,
): MatchState {
  if (previous.isOver) return previous;
  const state: MatchState = {
    ...previous,
    players: previous.players.map((player) => ({ ...player })),
    ball: { ...previous.ball },
    score: [...previous.score],
    shots: [...previous.shots],
    possession: [...previous.possession],
  };
  const active = state.players.find((player) => player.id === state.activePlayerId);
  if (!active) return state;
  const owner = state.players.find((player) => player.id === state.ball.ownerId);

  if (action === 'switch') {
    const candidate = nearestPlayer(state.players, 0, state.ball);
    if (candidate) state.activePlayerId = candidate.id;
    state.event = 'PLAYER SWITCHED';
    state.eventUntil = state.elapsedSeconds + 1.2;
    return state;
  }

  if (action === 'tackle') {
    if (owner?.team === 1 && distance(active, owner) < 112) {
      state.ball.ownerId = active.id;
      state.ball.vx = 0;
      state.ball.vy = 0;
      state.ball.x = active.x + 14;
      state.ball.y = active.y;
      state.event = 'CLEAN TACKLE  ·  POSSESSION WON';
    } else if (owner?.team === 0 && owner.id === active.id) {
      state.event = 'PROTECT THE BALL  ·  PASS OR MOVE';
    } else {
      state.event = 'PRESSING  ·  CLOSE DOWN THE BALL';
    }
    state.eventUntil = state.elapsedSeconds + 1.8;
    return state;
  }

  if (owner?.team !== 0 || owner.id !== active.id) {
    state.event = action === 'shoot' ? 'GET TO THE BALL TO SHOOT' : 'MOVE INTO SPACE TO RECEIVE';
    state.eventUntil = state.elapsedSeconds + 1.3;
    return state;
  }

  if (action === 'shoot') {
    beginShot(state, 0, input.y);
    state.event = 'SHOT  ·  HIT THE TARGET';
  } else {
    const dx = input.x || 1;
    const dy = input.y || 0;
    const magnitude = Math.hypot(dx, dy) || 1;
    const direction = { x: dx / magnitude, y: dy / magnitude };
    let target: Footballer | undefined;
    if (action === 'through') {
      target = state.players
        .filter((player) => player.team === 0 && player.role !== 'GK' && player.id !== active.id)
        .filter((player) => (player.x - active.x) * direction.x + (player.y - active.y) * direction.y > 25)
        .sort((a, b) => distance(a, active) - distance(b, active))[0];
      const targetX = active.x + direction.x * 270;
      const targetY = active.y + direction.y * 170;
      const vectorX = (target?.x ?? targetX) - active.x;
      const vectorY = (target?.y ?? targetY) - active.y;
      const length = Math.max(1, Math.hypot(vectorX, vectorY));
      state.ball = {
        x: active.x + 17,
        y: active.y,
        vx: (vectorX / length) * 430,
        vy: (vectorY / length) * 430,
        ownerId: null,
      };
      state.event = 'THROUGH BALL  ·  RUN ONTO IT';
    } else {
      target = state.players
        .filter((player) => player.team === 0 && player.role !== 'GK' && player.id !== active.id)
        .sort((a, b) => {
          const aDot = (a.x - active.x) * direction.x + (a.y - active.y) * direction.y;
          const bDot = (b.x - active.x) * direction.x + (b.y - active.y) * direction.y;
          const aScore = Math.hypot(a.x - active.x, a.y - active.y) - aDot * 0.55;
          const bScore = Math.hypot(b.x - active.x, b.y - active.y) - bDot * 0.55;
          return aScore - bScore;
        })[0];
      if (!target) return state;
      const vectorX = target.x - active.x;
      const vectorY = target.y - active.y;
      const length = Math.max(1, Math.hypot(vectorX, vectorY));
      state.ball = {
        x: active.x + 17,
        y: active.y,
        vx: (vectorX / length) * 330,
        vy: (vectorY / length) * 330,
        ownerId: null,
      };
      state.event = `PASS  ·  NO. ${target.number}`;
    }
  }
  state.eventUntil = state.elapsedSeconds + 1.5;
  return state;
}

export function stepMatch(previous: MatchState, input: MatchInput, dt: number): MatchState {
  if (previous.isOver) return previous;
  const elapsedSeconds = Math.min(90, previous.elapsedSeconds + dt);
  const state: MatchState = {
    ...previous,
    players: previous.players.map((player) => ({ ...player })),
    ball: { ...previous.ball },
    score: [...previous.score],
    shots: [...previous.shots],
    possession: [...previous.possession],
    elapsedSeconds,
  };
  if (elapsedSeconds >= 90 - 0.000001) {
    state.elapsedSeconds = 90;
    state.isOver = true;
    state.event = 'FULL TIME';
    state.eventUntil = elapsedSeconds + 999;
    return state;
  }
  if (elapsedSeconds >= 45 && previous.elapsedSeconds < 45) {
    state.event = 'SECOND HALF  ·  CHANGE ENDS';
    state.eventUntil = elapsedSeconds + 3;
  }

  const ball = state.ball;
  const owner = state.players.find((player) => player.id === ball.ownerId);
  const active = state.players.find((player) => player.id === state.activePlayerId);
  if (!active) return state;

  if (input.x !== 0 || input.y !== 0) {
    const sprinting = input.sprint && active.stamina > 2;
    const speed = sprinting ? 166 : 110;
    active.x = clamp(active.x + input.x * speed * dt, FIELD.left + 16, FIELD.right - 16);
    active.y = clamp(active.y + input.y * speed * dt, FIELD.top + 16, FIELD.bottom - 16);
    if (sprinting) active.stamina = Math.max(0, active.stamina - dt * 4.4);
    else active.stamina = Math.min(100, active.stamina + dt * 0.4);
  } else {
    active.stamina = Math.min(100, active.stamina + dt * 0.4);
  }

  for (const player of state.players) {
    if (player.id === active.id) continue;
    const teamHasBall = owner?.team === player.team;
    let targetX = player.homeX;
    let targetY = player.homeY;
    if (owner && player.id === owner.id) {
      const attacking = player.team === 0 ? 1 : -1;
      targetX = clamp(player.x + attacking * 82 * dt, FIELD.left + 24, FIELD.right - 24);
      targetY = player.y;
    } else if (owner && !teamHasBall && player.role !== 'GK') {
      const isNearestDefender =
        player.team === 1 &&
        distance(player, owner) ===
          Math.min(...state.players.filter((candidate) => candidate.team === 1 && candidate.role !== 'GK').map((candidate) => distance(candidate, owner)));
      if (isNearestDefender || (player.team === 0 && player.role === 'MID')) {
        targetX = owner.x;
        targetY = owner.y;
      } else {
        targetX = player.homeX + (owner.team === 0 ? 30 : -35);
      }
    } else if (player.role !== 'GK') {
      targetX = player.homeX + (player.team === 0 ? 28 : -28);
      targetY = clamp(player.homeY + Math.sin(elapsedSeconds * 0.85 + player.number) * 18, FIELD.top + 20, FIELD.bottom - 20);
    }
    moveToward(player, targetX, targetY, (player.role === 'GK' ? 35 : 62) * dt);
  }

  if (owner) {
    ball.x = owner.x + (owner.team === 0 ? 15 : -15);
    ball.y = owner.y;
    ball.vx = 0;
    ball.vy = 0;
    if (owner.team === 1 && owner.x < 390 && elapsedSeconds - Math.floor(elapsedSeconds) < dt) {
      beginShot(state, 1, (310 - owner.y) / 180);
      state.event = 'REDHAVEN ATTACKS';
      state.eventUntil = elapsedSeconds + 1.6;
    }
  } else {
    ball.x += ball.vx * dt;
    ball.y += ball.vy * dt;
    const drag = Math.pow(0.92, dt * 10);
    ball.vx *= drag;
    ball.vy *= drag;
    if (ball.y < FIELD.top + 8 || ball.y > FIELD.bottom - 8) {
      ball.vy *= -0.62;
      ball.y = clamp(ball.y, FIELD.top + 8, FIELD.bottom - 8);
    }
    for (const keeper of state.players.filter((player) => player.role === 'GK')) {
      const attackingRight = ball.vx > 0 && keeper.team === 1;
      const attackingLeft = ball.vx < 0 && keeper.team === 0;
      if ((attackingRight || attackingLeft) && distance(ball, keeper) < 28) {
        ball.vx *= -0.5;
        ball.vy += (ball.y - keeper.y) * 1.4;
        state.event = 'SAVED BY THE KEEPER';
        state.eventUntil = elapsedSeconds + 1.8;
      }
    }
    if (ball.x < FIELD.left || ball.x > FIELD.right) {
      const goal = ball.y > 248 && ball.y < 372;
      if (goal) {
        const scoringTeam: TeamId = ball.x > FIELD.right ? 0 : 1;
        state.score[scoringTeam] += 1;
        state.event = scoringTeam === 0 ? 'GOAL!  ·  NORTHSIDE' : 'GOAL  ·  REDHAVEN';
        state.eventUntil = elapsedSeconds + 4;
        resetAfterGoal(state, scoringTeam === 0 ? 1 : 0);
      } else {
        ball.x = clamp(ball.x, FIELD.left + 4, FIELD.right - 4);
        ball.vx *= -0.48;
        state.event = 'GOAL KICK';
        state.eventUntil = elapsedSeconds + 1.5;
      }
    } else {
      const pickup = state.players
        .filter((player) => player.role !== 'GK')
        .sort((a, b) => distance(a, ball) - distance(b, ball))[0];
      if (pickup && distance(pickup, ball) < 19 && Math.hypot(ball.vx, ball.vy) < 310) {
        ball.ownerId = pickup.id;
        ball.vx = 0;
        ball.vy = 0;
        if (pickup.team === 0) state.activePlayerId = pickup.id;
      }
    }
    if (ball.ownerId) {
      const keeper = state.players.find((player) => player.id === ball.ownerId);
      if (keeper) {
        ball.x = keeper.x + (keeper.team === 0 ? 15 : -15);
        ball.y = keeper.y;
        ball.vx = 0;
        ball.vy = 0;
      }
    }
  }

  const currentOwner = state.players.find((player) => player.id === ball.ownerId);
  if (currentOwner?.team === 0) {
    const pressure = state.players.find(
      (player) => player.team === 1 && player.role !== 'GK' && distance(player, currentOwner) < 22,
    );
    if (pressure && Math.floor(elapsedSeconds * 2.7) % 5 === 0) {
      ball.ownerId = pressure.id;
      state.event = 'REDHAVEN WINS THE BALL';
      state.eventUntil = elapsedSeconds + 1.5;
    }
  }

  if (currentOwner?.team === 0) state.possession[0] = Math.min(76, state.possession[0] + dt * 0.28);
  else state.possession[0] = Math.max(24, state.possession[0] - dt * 0.28);
  state.possession[1] = 100 - state.possession[0];
  if (elapsedSeconds >= state.eventUntil && state.event !== 'KICK-OFF  ·  YOU ATTACK RIGHT') state.event = '';
  return state;
}
