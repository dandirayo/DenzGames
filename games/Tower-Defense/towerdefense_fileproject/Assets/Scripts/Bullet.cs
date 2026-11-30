using UnityEngine;

public class Bullet : MonoBehaviour
{
    int _bulletPower;
    float _bulletSpeed;
    float _bulletSplashRadius;
    float _slowPercent;
    float _slowDuration;
    Enemy _targetEnemy;

    void FixedUpdate()
    {
        if (_targetEnemy == null)
            return;

        if (!_targetEnemy.gameObject.activeSelf)
        {
            gameObject.SetActive(false);
            _targetEnemy = null;
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, _targetEnemy.transform.position, _bulletSpeed * Time.fixedDeltaTime);
        Vector3 direction = _targetEnemy.transform.position - transform.position;
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, targetAngle - 90f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (_targetEnemy == null || !collision.gameObject.Equals(_targetEnemy.gameObject))
            return;

        Enemy target = _targetEnemy;
        gameObject.SetActive(false);
        _targetEnemy = null;

        if (_bulletSplashRadius > 0f)
            LevelManager.Instance.ExplodeAt(transform.position, _bulletSplashRadius, _bulletPower, _slowPercent, _slowDuration);
        else
        {
            target.ReduceEnemyHealth(_bulletPower);
            if (_slowPercent > 0f)
                target.ApplySlow(_slowPercent, _slowDuration);
        }
    }

    public void SetProperties(int power, float speed, float splashRadius, float slowPercent, float slowDuration)
    {
        _bulletPower = power;
        _bulletSpeed = speed;
        _bulletSplashRadius = splashRadius;
        _slowPercent = slowPercent;
        _slowDuration = slowDuration;
    }

    public void SetTargetEnemy(Enemy enemy)
    {
        _targetEnemy = enemy;
    }
}
