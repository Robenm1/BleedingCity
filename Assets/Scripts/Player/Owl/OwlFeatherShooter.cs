using UnityEngine;

public class OwlFeatherShooter : MonoBehaviour
{
    public SnowOwlFeather featherPrefab;
    public Transform firePoint;
    public LayerMask enemyLayers;
    public float fireInterval = 0.35f;

    private float _t;
    private CapitalOwlMotor street;
    private int _sharedOwnerId;
    private PlayerStats _stats;

    private void Awake()
    {
        _stats = GetComponent<PlayerStats>();
        street = GetComponent<CapitalOwlMotor>();
        if (_sharedOwnerId == 0) _sharedOwnerId = gameObject.GetInstanceID();
    }

    public void SetSharedOwnerId(int id) => _sharedOwnerId = id;
    public void SetRangeSource(PlayerStats stats) { _stats=stats; street=stats.GetComponent<CapitalOwlMotor>(); }

    private void Update()
    {
        _t -= Time.deltaTime;
        if (_t > 0f) return;

        // Auto-shoot within range
        float range = _stats ? _stats.GetAttackRange() : 6f;
        var target = FindClosestEnemyInRange(range);
        if (!target) return;

        FireAt(target.position);

        // Use attack delay from stats
        float delay = _stats ? _stats.GetAttackDelay() : fireInterval;
        _t = delay;
    }

    private Transform FindClosestEnemyInRange(float range)
    {
        if(street){
            Transform nearest=null;
            float limit=range*range;
            foreach(var col in Physics.OverlapSphere(transform.position+Vector3.up,range,enemyLayers,QueryTriggerInteraction.Collide)){
                var health=col.GetComponentInParent<EnemyHealth>();
                if(!health)continue;
                var diff=health.transform.position-transform.position;
                float sq=diff.x*diff.x+diff.z*diff.z;
                if(sq<=limit){limit=sq;nearest=health.transform;}
            }
            return nearest;
        }
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, range, enemyLayers);
        Transform best = null;
        float bestD = float.PositiveInfinity;

        foreach (var h in hits)
        {
            if (!h) continue;
            float d = (h.transform.position - transform.position).sqrMagnitude;
            if (d < bestD) { bestD = d; best = h.transform; }
        }
        return best;
    }

    public void FireAt(Vector3 worldPos)
    {
        if (!featherPrefab || !_stats) return;

        Vector3 from = firePoint ? firePoint.position : transform.position;
        if(street)from=transform.position+Vector3.up;
        var delta=worldPos-from;
        Vector2 dir = street ? new Vector2(delta.x,delta.z).normalized : (Vector2)delta.normalized;

        var f = Instantiate(featherPrefab, from, Quaternion.identity);

        // Get speed from stats
        float speed = _stats.GetProjectileSpeed();

        // Init feather with stats reference (no damage parameter - feather reads from stats)
        f.Init(
            ownerTf: transform,
            ownerKey: _sharedOwnerId,
            direction: dir,
            speed: speed,
            enemies: enemyLayers,
            ownerStats: _stats
        );
        GetComponentInChildren<OwlGameplayVisual>()?.Throw(dir);
        if(street)f.OnStreet(street.view);
    }
}
