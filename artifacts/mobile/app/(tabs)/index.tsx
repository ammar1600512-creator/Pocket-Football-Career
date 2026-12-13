import React, { useEffect, useMemo, useRef, useState } from 'react';
import {
  PanResponder,
  Platform,
  Pressable,
  StatusBar,
  StyleSheet,
  Text,
  View,
  useWindowDimensions,
} from 'react-native';
import { useSafeAreaInsets } from 'react-native-safe-area-context';
import Svg, { Circle, Ellipse, Line, Path, Rect, Text as SvgText } from 'react-native-svg';
import * as Haptics from 'expo-haptics';
import { Feather } from '@expo/vector-icons';
import { useColors } from '@/hooks/useColors';
import {
  FIELD,
  MatchAction,
  MatchState,
  createMatch,
  performAction,
  stepMatch,
} from '@/game/engine';

const JOYSTICK_RADIUS = 48;
const TICK_MS = 50;

function Pitch({ match }: { match: MatchState }) {
  const field = FIELD;
  return (
    <Svg
      accessibilityLabel="Live football pitch with both teams and the ball"
      viewBox="0 0 1200 620"
      preserveAspectRatio="xMidYMid meet"
      style={styles.pitch}
    >
      <Rect width="1200" height="620" fill="#0B1711" />
      <Rect x="0" y="0" width="1200" height="40" fill="#102119" />
      <Rect x="0" y="580" width="1200" height="40" fill="#102119" />
      {Array.from({ length: 24 }, (_, index) => (
        <Circle
          key={`crowd-top-${index}`}
          cx={24 + index * 50}
          cy={20 + (index % 3) * 5}
          r={4 + (index % 2)}
          fill={index % 4 === 0 ? '#B4CF70' : '#597A5E'}
          opacity={0.56}
        />
      ))}
      {Array.from({ length: 24 }, (_, index) => (
        <Circle
          key={`crowd-bottom-${index}`}
          cx={24 + index * 50}
          cy={596 + (index % 3) * 5}
          r={4 + (index % 2)}
          fill={index % 5 === 0 ? '#D1B979' : '#597A5E'}
          opacity={0.48}
        />
      ))}
      <Rect
        x={field.left}
        y={field.top}
        width={field.right - field.left}
        height={field.bottom - field.top}
        rx="5"
        fill="#275C35"
        stroke="#DCE8CF"
        strokeOpacity="0.78"
        strokeWidth="3"
      />
      {Array.from({ length: 8 }, (_, index) => (
        <Rect
          key={`mow-${index}`}
          x={field.left + index * 132}
          y={field.top + 2}
          width="66"
          height={field.bottom - field.top - 4}
          fill="#FFFFFF"
          opacity={index % 2 === 0 ? 0.035 : 0}
        />
      ))}
      <Line x1="600" y1={field.top} x2="600" y2={field.bottom} stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Circle cx="600" cy="310" r="88" fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Circle cx="600" cy="310" r="4" fill="#E5EFDA" />
      <Rect x={field.left} y="187" width="150" height="246" fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Rect x={field.left} y="250" width="54" height="120" fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Rect x={field.right - 150} y="187" width="150" height="246" fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Rect x={field.right - 54} y="250" width="54" height="120" fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Path d={`M ${field.left} 268 Q ${field.left + 60} 310 ${field.left} 352`} fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Path d={`M ${field.right} 268 Q ${field.right - 60} 310 ${field.right} 352`} fill="none" stroke="#E5EFDA" strokeOpacity="0.8" strokeWidth="2.5" />
      <Rect x="8" y="255" width="64" height="110" rx="4" fill="#D6E5C8" opacity="0.35" stroke="#E5EFDA" strokeWidth="2" />
      <Rect x="1128" y="255" width="64" height="110" rx="4" fill="#D6E5C8" opacity="0.35" stroke="#E5EFDA" strokeWidth="2" />
      {match.players.map((player) => {
        const isActive = player.id === match.activePlayerId;
        const isHome = player.team === 0;
        return (
          <React.Fragment key={player.id}>
            {isActive && (
              <Ellipse
                cx={player.x}
                cy={player.y + 14}
                rx="24"
                ry="8"
                fill="#05110A"
                opacity="0.38"
              />
            )}
            {isActive && (
              <Circle
                cx={player.x}
                cy={player.y}
                r="21"
                fill="none"
                stroke="#D8FF75"
                strokeWidth="3"
                opacity="0.95"
              />
            )}
            <Circle
              cx={player.x}
              cy={player.y}
              r={player.role === 'GK' ? 15 : 13}
              fill={isHome ? '#E9F0E2' : '#D96556'}
              stroke={isHome ? '#173222' : '#F4B7A6'}
              strokeWidth="2"
            />
            <SvgText
              x={player.x}
              y={player.y + 4}
              textAnchor="middle"
              fontSize="10"
              fontWeight="700"
              fill={isHome ? '#173222' : '#FFFFFF'}
            >
              {player.number}
            </SvgText>
          </React.Fragment>
        );
      })}
      <Circle cx={match.ball.x + 2} cy={match.ball.y + 3} r="9" fill="#06110A" opacity="0.38" />
      <Circle cx={match.ball.x} cy={match.ball.y} r="7" fill="#FAFAEF" stroke="#1B241B" strokeWidth="1.5" />
      <Path d={`M ${match.ball.x - 2} ${match.ball.y - 3} l 4 1 1 4 -4 2 -3 -3 z`} fill="#203323" />
    </Svg>
  );
}

function ActionButton({
  label,
  icon,
  tone,
  size = 54,
  onPress,
  disabled,
  testID,
}: {
  label: string;
  icon: keyof typeof Feather.glyphMap;
  tone: 'primary' | 'dark' | 'alert';
  size?: number;
  onPress: () => void;
  disabled?: boolean;
  testID: string;
}) {
  const colors = useColors();
  const backgroundColor =
    tone === 'primary'
      ? colors.primary
      : tone === 'alert'
        ? colors.destructive
        : '#173026';
  const foregroundColor =
    tone === 'primary' ? colors.primaryForeground : '#F4F8EC';
  return (
    <Pressable
      accessibilityRole="button"
      accessibilityLabel={label}
      testID={testID}
      disabled={disabled}
      onPress={onPress}
      style={({ pressed }) => [
        styles.actionButton,
        {
          width: size,
          height: size,
          borderRadius: size / 2,
          backgroundColor,
          opacity: disabled ? 0.4 : pressed ? 0.78 : 1,
          transform: [{ scale: pressed ? 0.94 : 1 }],
        },
      ]}
    >
      <Feather name={icon} size={size > 56 ? 21 : 18} color={foregroundColor} />
      <Text style={[styles.actionLabel, { color: foregroundColor }]}>{label}</Text>
    </Pressable>
  );
}

export default function MatchScreen() {
  const colors = useColors();
  const insets = useSafeAreaInsets();
  const { width, height } = useWindowDimensions();
  const [match, setMatch] = useState<MatchState>(() => createMatch());
  const [paused, setPaused] = useState(false);
  const [stick, setStick] = useState({ x: 0, y: 0 });
  const inputRef = useRef({ x: 0, y: 0, sprint: false });
  const matchRef = useRef(match);
  const landscape = width >= height;
  const currentPlayer = match.players.find((player) => player.id === match.activePlayerId);
  const playerName = currentPlayer?.role === 'GK' ? 'Goalkeeper' : `No. ${currentPlayer?.number ?? 9}`;
  const clock = Math.min(90, Math.floor(match.elapsedSeconds));
  const halfLabel = clock >= 45 ? 'SECOND HALF' : 'FIRST HALF';
  const clockLabel = `${String(clock).padStart(2, '0')}:${String(Math.floor((match.elapsedSeconds % 1) * 60)).padStart(2, '0')}`;

  useEffect(() => {
    matchRef.current = match;
  }, [match]);

  useEffect(() => {
    const timer = setInterval(() => {
      if (!paused && !matchRef.current.isOver) {
        const next = stepMatch(matchRef.current, inputRef.current, TICK_MS / 1000);
        matchRef.current = next;
        setMatch(next);
      }
    }, TICK_MS);
    return () => clearInterval(timer);
  }, [paused]);

  const joystickResponder = useMemo(
    () =>
      PanResponder.create({
        onStartShouldSetPanResponder: () => true,
        onMoveShouldSetPanResponder: () => true,
        onPanResponderGrant: (event) => {
          const { locationX, locationY } = event.nativeEvent;
          updateStick(locationX, locationY);
        },
        onPanResponderMove: (event, gesture) => {
          const x = gesture.dx + JOYSTICK_RADIUS;
          const y = gesture.dy + JOYSTICK_RADIUS;
          updateStick(x, y);
        },
        onPanResponderRelease: releaseStick,
        onPanResponderTerminate: releaseStick,
      }),
    [],
  );

  function updateStick(x: number, y: number) {
    const center = JOYSTICK_RADIUS;
    let dx = x - center;
    let dy = y - center;
    const distance = Math.sqrt(dx * dx + dy * dy);
    if (distance > center) {
      dx = (dx / distance) * center;
      dy = (dy / distance) * center;
    }
    const normalized = { x: dx / center, y: dy / center };
    inputRef.current = { ...inputRef.current, x: normalized.x, y: normalized.y };
    setStick({ x: dx, y: dy });
  }

  function releaseStick() {
    inputRef.current = { ...inputRef.current, x: 0, y: 0 };
    setStick({ x: 0, y: 0 });
  }

  function trigger(action: MatchAction) {
    if (paused || matchRef.current.isOver) return;
    const next = performAction(matchRef.current, action, inputRef.current);
    matchRef.current = next;
    setMatch(next);
    void Haptics.impactAsync(Haptics.ImpactFeedbackStyle.Light);
  }

  function restartMatch() {
    const fresh = createMatch();
    matchRef.current = fresh;
    setMatch(fresh);
    setPaused(false);
    releaseStick();
  }

  function switchPlayer() {
    const next = performAction(matchRef.current, 'switch', inputRef.current);
    matchRef.current = next;
    setMatch(next);
    void Haptics.selectionAsync();
  }

  function toggleSprint(value: boolean) {
    inputRef.current = { ...inputRef.current, sprint: value };
  }

  function pauseOrResume() {
    setPaused((current) => !current);
    void Haptics.selectionAsync();
  }

  const safeStyle = {
    paddingLeft: Math.max(insets.left, 12),
    paddingRight: Math.max(insets.right, 12),
    paddingTop: Platform.OS === 'web' ? Math.max(insets.top, 18) : insets.top,
    paddingBottom: Platform.OS === 'web' ? Math.max(insets.bottom, 14) : insets.bottom,
  };

  return (
    <View style={[styles.screen, safeStyle]}>
      <StatusBar hidden />
      <View style={styles.topBar}>
        <View style={styles.competition}>
          <View style={[styles.liveDot, { backgroundColor: colors.primary }]} />
          <View>
            <Text style={styles.competitionTitle}>TOUCHLINE CUP</Text>
            <Text style={styles.competitionSub}>{halfLabel}  ·  MATCHDAY 01</Text>
          </View>
        </View>
        <View style={styles.scoreboard}>
          <View style={styles.teamTag}>
            <View style={[styles.teamSwatch, { backgroundColor: '#E9F0E2' }]} />
            <Text style={styles.teamName}>NORTHSIDE</Text>
          </View>
          <Text style={styles.scoreText}>{match.score[0]}  :  {match.score[1]}</Text>
          <View style={[styles.teamTag, styles.awayTeamTag]}>
            <Text style={styles.teamName}>REDHAVEN</Text>
            <View style={[styles.teamSwatch, { backgroundColor: '#D96556' }]} />
          </View>
        </View>
        <View style={styles.topRight}>
          <View style={styles.clockChip}>
            <Text style={styles.clockText}>{clockLabel}</Text>
          </View>
          <Pressable
            accessibilityRole="button"
            accessibilityLabel={paused ? 'Resume match' : 'Pause match'}
            testID="pause-match"
            onPress={pauseOrResume}
            style={({ pressed }) => [styles.pauseButton, { opacity: pressed ? 0.65 : 1 }]}
          >
            <Feather name={paused ? 'play' : 'pause'} size={16} color="#F4F8EC" />
          </Pressable>
        </View>
      </View>

      <View style={styles.matchBody}>
        <View style={styles.leftHud}>
          <View style={styles.playerCard}>
            <Text style={styles.hudEyebrow}>CONTROLLED PLAYER</Text>
            <Text style={styles.playerName}>{playerName}</Text>
            <View style={styles.staminaLine}>
              <View style={styles.staminaTrack}>
                <View
                  style={[
                    styles.staminaFill,
                    {
                      width: `${Math.max(0, Math.min(100, currentPlayer?.stamina ?? 100))}%`,
                      backgroundColor: colors.primary,
                    },
                  ]}
                />
              </View>
              <Text style={styles.staminaText}>{Math.round(currentPlayer?.stamina ?? 100)}%</Text>
            </View>
          </View>
          <View style={styles.pitchKey}>
            <View style={styles.keyRow}><View style={styles.keyDot} /><Text style={styles.keyText}>YOU</Text></View>
            <View style={styles.keyRow}><View style={[styles.keyDot, styles.opponentKeyDot]} /><Text style={styles.keyText}>CPU</Text></View>
          </View>
        </View>

        <View style={styles.pitchFrame}>
          <Pitch match={match} />
          {(paused || match.isOver) && (
            <View style={styles.overlay}>
              <Text style={styles.overlayEyebrow}>{match.isOver ? 'FULL TIME' : 'MATCH PAUSED'}</Text>
              <Text style={styles.overlayScore}>{match.score[0]} — {match.score[1]}</Text>
              <Pressable
                accessibilityRole="button"
                testID={match.isOver ? 'play-again' : 'resume-match'}
                onPress={match.isOver ? restartMatch : pauseOrResume}
                style={({ pressed }) => [styles.overlayButton, { backgroundColor: colors.primary, opacity: pressed ? 0.8 : 1 }]}
              >
                <Text style={[styles.overlayButtonText, { color: colors.primaryForeground }]}>
                  {match.isOver ? 'PLAY AGAIN' : 'RESUME MATCH'}
                </Text>
                <Feather name={match.isOver ? 'rotate-ccw' : 'play'} size={15} color={colors.primaryForeground} />
              </Pressable>
            </View>
          )}
          {!!match.event && !paused && !match.isOver && (
            <View pointerEvents="none" style={styles.eventToast}>
              <Text style={styles.eventText}>{match.event}</Text>
            </View>
          )}
        </View>

        <View style={styles.rightHud}>
          <View style={styles.statsColumn}>
            <Text style={styles.hudEyebrow}>MATCH</Text>
            <Text style={styles.matchStat}>{match.possession[0]}% <Text style={styles.matchStatLabel}>POS</Text></Text>
            <Text style={styles.matchStat}>{match.shots[0]} <Text style={styles.matchStatLabel}>SHOTS</Text></Text>
          </View>
          <View style={styles.momentumBar}>
            <View style={[styles.momentumHome, { width: `${match.possession[0]}%` }]} />
            <View style={styles.momentumAway} />
          </View>
        </View>
      </View>

      <View style={styles.controlBar}>
        <View style={styles.leftControls}>
          <View
            {...joystickResponder.panHandlers}
            accessibilityRole="adjustable"
            accessibilityLabel="Movement joystick"
            testID="movement-joystick"
            style={styles.joystick}
          >
            <View style={styles.joystickInner}>
              <Feather name="move" size={18} color="#90A88D" />
            </View>
            <View
              pointerEvents="none"
              style={[
                styles.joystickKnob,
                { transform: [{ translateX: stick.x }, { translateY: stick.y }] },
              ]}
            />
          </View>
          <View style={styles.playerControl}>
            <Text style={styles.hudEyebrow}>MOVE</Text>
            <Text style={styles.playerControlName}>{playerName}</Text>
            <Text style={styles.controlHint}>DRAG TO RUN</Text>
          </View>
        </View>

        <View style={styles.actionCluster}>
          <Pressable
            accessibilityRole="button"
            accessibilityLabel="Sprint"
            testID="sprint-control"
            onPressIn={() => toggleSprint(true)}
            onPressOut={() => toggleSprint(false)}
            style={({ pressed }) => [styles.sprintButton, { opacity: pressed ? 0.75 : 1 }]}
          >
            <Feather name="wind" size={17} color="#D4E5CC" />
            <Text style={styles.actionLabel}>SPRINT</Text>
          </Pressable>
          <ActionButton label="PASS" icon="corner-up-right" tone="dark" onPress={() => trigger('pass')} disabled={match.isOver || paused} testID="pass-control" />
          <ActionButton label="THROUGH" icon="fast-forward" tone="dark" size={58} onPress={() => trigger('through')} disabled={match.isOver || paused} testID="through-control" />
          <ActionButton label="SWITCH" icon="refresh-cw" tone="dark" onPress={switchPlayer} disabled={match.isOver || paused} testID="switch-control" />
          <ActionButton label="TACKLE" icon="shield" tone="alert" onPress={() => trigger('tackle')} disabled={match.isOver || paused} testID="tackle-control" />
          <ActionButton label="SHOOT" icon="target" tone="primary" size={66} onPress={() => trigger('shoot')} disabled={match.isOver || paused} testID="shoot-control" />
        </View>
      </View>
      <Text accessibilityLiveRegion="polite" style={styles.srOnly}>
        {paused ? 'Match paused' : match.isOver ? 'Full time' : `Match time ${clockLabel}. ${match.event ?? ''}`}
      </Text>
    </View>
  );
}

const styles = StyleSheet.create({
  screen: {
    flex: 1,
    backgroundColor: '#071411',
    gap: 7,
  },
  topBar: {
    minHeight: 46,
    maxHeight: 54,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingHorizontal: 8,
    gap: 14,
  },
  competition: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 9,
    flex: 1,
  },
  liveDot: {
    width: 8,
    height: 8,
    borderRadius: 4,
  },
  competitionTitle: {
    color: '#F4F8EC',
    fontSize: 11,
    fontWeight: '800',
    letterSpacing: 1.5,
  },
  competitionSub: {
    marginTop: 3,
    color: '#92A496',
    fontSize: 8,
    fontWeight: '700',
    letterSpacing: 1,
  },
  scoreboard: {
    minWidth: 274,
    height: 41,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: '#13251D',
    borderRadius: 12,
    paddingHorizontal: 12,
    gap: 13,
    borderWidth: 1,
    borderColor: '#263A2E',
  },
  teamTag: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
  },
  awayTeamTag: {
    justifyContent: 'flex-end',
  },
  teamSwatch: {
    width: 8,
    height: 8,
    borderRadius: 3,
  },
  teamName: {
    color: '#C4D0C2',
    fontSize: 8,
    fontWeight: '800',
    letterSpacing: 0.6,
  },
  scoreText: {
    color: '#F4F8EC',
    fontSize: 20,
    fontWeight: '800',
    letterSpacing: 1,
    minWidth: 57,
    textAlign: 'center',
  },
  topRight: {
    flex: 1,
    flexDirection: 'row',
    justifyContent: 'flex-end',
    alignItems: 'center',
    gap: 8,
  },
  clockChip: {
    paddingHorizontal: 10,
    height: 31,
    alignItems: 'center',
    justifyContent: 'center',
    borderRadius: 8,
    backgroundColor: '#15261E',
  },
  clockText: {
    color: '#D9E7D0',
    fontSize: 12,
    fontWeight: '800',
    fontVariant: ['tabular-nums'],
  },
  pauseButton: {
    height: 34,
    width: 34,
    borderRadius: 10,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: '#21362A',
  },
  matchBody: {
    flex: 1,
    minHeight: 130,
    flexDirection: 'row',
    alignItems: 'stretch',
    gap: 8,
  },
  leftHud: {
    width: 104,
    justifyContent: 'space-between',
    paddingVertical: 9,
    paddingLeft: 3,
  },
  playerCard: {
    gap: 5,
  },
  hudEyebrow: {
    color: '#8DA18F',
    fontSize: 7,
    fontWeight: '800',
    letterSpacing: 1.1,
  },
  playerName: {
    color: '#F4F8EC',
    fontSize: 12,
    fontWeight: '800',
  },
  staminaLine: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 5,
  },
  staminaTrack: {
    flex: 1,
    height: 4,
    borderRadius: 3,
    overflow: 'hidden',
    backgroundColor: '#2E4335',
  },
  staminaFill: {
    height: 4,
    borderRadius: 3,
  },
  staminaText: {
    width: 24,
    color: '#C1D0BF',
    fontSize: 8,
    fontWeight: '700',
  },
  pitchKey: {
    gap: 7,
  },
  keyRow: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 6,
  },
  keyDot: {
    width: 8,
    height: 8,
    borderRadius: 5,
    backgroundColor: '#E9F0E2',
  },
  opponentKeyDot: {
    backgroundColor: '#D96556',
  },
  keyText: {
    color: '#829385',
    fontSize: 7,
    fontWeight: '800',
    letterSpacing: 1,
  },
  pitchFrame: {
    flex: 1,
    overflow: 'hidden',
    borderRadius: 13,
    borderWidth: 1,
    borderColor: '#47634A',
    backgroundColor: '#153620',
  },
  pitch: {
    width: '100%',
    height: '100%',
  },
  rightHud: {
    width: 76,
    paddingVertical: 10,
    alignItems: 'flex-end',
    justifyContent: 'space-between',
  },
  statsColumn: {
    alignItems: 'flex-end',
    gap: 4,
  },
  matchStat: {
    color: '#F4F8EC',
    fontSize: 10,
    fontWeight: '800',
  },
  matchStatLabel: {
    color: '#8DA18F',
    fontSize: 7,
  },
  momentumBar: {
    width: 58,
    height: 4,
    borderRadius: 3,
    overflow: 'hidden',
    flexDirection: 'row',
    backgroundColor: '#D96556',
  },
  momentumHome: {
    height: '100%',
    backgroundColor: '#D7F17B',
  },
  momentumAway: {
    flex: 1,
    height: '100%',
  },
  controlBar: {
    height: 96,
    minHeight: 86,
    flexDirection: 'row',
    alignItems: 'center',
    justifyContent: 'space-between',
    paddingHorizontal: 6,
    gap: 12,
  },
  leftControls: {
    flexDirection: 'row',
    alignItems: 'center',
    gap: 12,
    minWidth: 188,
  },
  joystick: {
    width: JOYSTICK_RADIUS * 2,
    height: JOYSTICK_RADIUS * 2,
    borderRadius: JOYSTICK_RADIUS,
    backgroundColor: '#182A20',
    borderColor: '#304B36',
    borderWidth: 1,
    alignItems: 'center',
    justifyContent: 'center',
  },
  joystickInner: {
    width: 45,
    height: 45,
    borderRadius: 23,
    borderWidth: 1,
    borderColor: '#415C44',
    alignItems: 'center',
    justifyContent: 'center',
  },
  joystickKnob: {
    position: 'absolute',
    width: 34,
    height: 34,
    borderRadius: 17,
    backgroundColor: '#C7F36B',
    borderWidth: 2,
    borderColor: '#E9F8C1',
    shadowColor: '#000000',
    shadowOpacity: 0.28,
    shadowRadius: 4,
    elevation: 3,
  },
  playerControl: {
    gap: 5,
  },
  playerControlName: {
    color: '#EDF3E7',
    fontSize: 11,
    fontWeight: '800',
  },
  controlHint: {
    color: '#85978A',
    fontSize: 7,
    fontWeight: '700',
    letterSpacing: 0.8,
  },
  actionCluster: {
    flex: 1,
    flexDirection: 'row',
    justifyContent: 'flex-end',
    alignItems: 'center',
    gap: 8,
  },
  actionButton: {
    justifyContent: 'center',
    alignItems: 'center',
    gap: 1,
    borderWidth: 1,
    borderColor: '#456050',
  },
  actionLabel: {
    fontSize: 7,
    fontWeight: '900',
    letterSpacing: 0.45,
  },
  sprintButton: {
    height: 47,
    minWidth: 48,
    borderRadius: 13,
    backgroundColor: '#1B3024',
    borderWidth: 1,
    borderColor: '#3D5843',
    alignItems: 'center',
    justifyContent: 'center',
    gap: 2,
  },
  overlay: {
    ...StyleSheet.absoluteFill,
    alignItems: 'center',
    justifyContent: 'center',
    backgroundColor: 'rgba(5, 16, 11, 0.79)',
  },
  overlayEyebrow: {
    color: '#C2D0C1',
    fontSize: 9,
    fontWeight: '800',
    letterSpacing: 2,
  },
  overlayScore: {
    color: '#F4F8EC',
    fontSize: 42,
    fontWeight: '900',
    marginVertical: 3,
  },
  overlayButton: {
    minHeight: 38,
    borderRadius: 10,
    paddingHorizontal: 15,
    flexDirection: 'row',
    alignItems: 'center',
    gap: 8,
  },
  overlayButtonText: {
    fontSize: 9,
    fontWeight: '900',
    letterSpacing: 0.7,
  },
  eventToast: {
    position: 'absolute',
    top: 8,
    alignSelf: 'center',
    paddingHorizontal: 11,
    paddingVertical: 6,
    borderRadius: 8,
    backgroundColor: 'rgba(7, 20, 17, 0.87)',
    borderWidth: 1,
    borderColor: 'rgba(206, 236, 158, 0.36)',
  },
  eventText: {
    color: '#E5F4CA',
    fontSize: 8,
    fontWeight: '900',
    letterSpacing: 0.8,
  },
  srOnly: {
    position: 'absolute',
    width: 1,
    height: 1,
    opacity: 0,
  },
});
