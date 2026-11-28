using DesignPattern.ObjectPooling;
using UnityEngine;

namespace Attack.Separate
{
    public class Bullet : MonoBehaviour
    {
        [SerializeField] private PooledObject _pooledObject;

        [SerializeField] private float _bulletSpeed;
        [SerializeField] private float _lifeTime;

        private GameObject _enemy;
        private Rigidbody[] _bullets;
        private Vector3[] _initLocalPositions;
        private Quaternion[] _initLocalRotations;

        private float _countLifeTime;
        private void Awake()
        {
            _bullets = GetComponentsInChildren<Rigidbody>();
            _initLocalPositions = new Vector3[_bullets.Length];
            _initLocalRotations = new Quaternion[_bullets.Length];

            for (int i = 0; i < _bullets.Length; i++)
            {
                _initLocalPositions[i] = _bullets[i].transform.localPosition;
                _initLocalRotations[i] = _bullets[i].transform.localRotation;
            }
        }

        private void OnEnable()
        {
            _countLifeTime = 0f;
        }

        private void OnDisable()
        {
            _enemy = null;
        }

        private void Update()
        {
            _countLifeTime += Time.deltaTime;
            if (_countLifeTime >= _lifeTime)
            {
                _pooledObject.Release(_pooledObject.gameObject.name);
                return;
            }

            BulletMove();
        }

        public void SetTarget(GameObject target)
        {
            _enemy = target;
            ResetBulletChild();
        }

        private Vector3 DirToTarget(Vector3 fromPos)
        {
            if (_enemy == null) return transform.forward;
            var dir = _enemy.transform.position - fromPos;
            dir.y = 0;

            return dir.sqrMagnitude > 0.0001f ? dir.normalized : transform.forward;
        }

        private void ResetBulletChild()
        {
            for (int i = 0; i < _bullets.Length; i++)
            {
                _bullets[i].linearVelocity = Vector3.zero;
                _bullets[i].angularVelocity = Vector3.zero;

                _bullets[i].transform.localPosition = _initLocalPositions[i];
                _bullets[i].transform.localRotation = _initLocalRotations[i];
            }
            UnityEngine.Physics.SyncTransforms();
        }

        private void BulletMove()
        {
            float step = _bulletSpeed * Time.deltaTime;
            foreach (var bullet in _bullets)
            {
                var currentPos = bullet.position;
                var dir = DirToTarget(currentPos);
                bullet.MovePosition(currentPos + dir * step);
            }
        }
    }
}
