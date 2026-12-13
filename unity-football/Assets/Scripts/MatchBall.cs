using UnityEngine;

public class MatchBall : MonoBehaviour
{
    public Footballer Owner { get; private set; }
    public Rigidbody Body { get; private set; }
    public FootballTeam LastTouchTeam { get; private set; }
    public bool IsFree => Owner == null;

    private void Awake()
    {
        Body = GetComponent<Rigidbody>();
    }

    private void LateUpdate()
    {
        if (Owner == null)
        {
            return;
        }

        var attackDirection = Owner.Team == FootballTeam.Northside ? 1f : -1f;
        transform.position = Owner.transform.position + new Vector3(attackDirection * 0.88f, 0.48f, 0f);
        transform.rotation = Quaternion.Euler(0f, Time.time * 240f, 0f);
    }

    public void GiveTo(Footballer footballer)
    {
        Owner = footballer;
        LastTouchTeam = footballer.Team;
        Body.velocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
        Body.useGravity = false;
        Body.isKinematic = true;
    }

    public void KickTowards(Vector3 target, float speed, float lift)
    {
        if (Owner != null) LastTouchTeam = Owner.Team;
        Owner = null;
        Body.isKinematic = false;
        Body.useGravity = true;
        var origin = transform.position;
        var direction = target - origin;
        direction.y = 0f;
        direction.Normalize();
        Body.velocity = direction * speed + Vector3.up * lift;
        Body.angularVelocity = new Vector3(0f, 0f, 18f);
    }

    public void ResetAt(Vector3 position, Footballer owner)
    {
        Owner = owner;
        if (owner != null) LastTouchTeam = owner.Team;
        transform.position = position;
        Body.velocity = Vector3.zero;
        Body.angularVelocity = Vector3.zero;
        Body.useGravity = owner == null;
        Body.isKinematic = owner != null;
    }
}
