using UnityEngine;
using Zenject;

public class PlayerMover : MonoBehaviour
{
    private const float MinimumMagnitude = 0.000001f;

    [Inject] private PlayerInputReader _inputReader;
    [SerializeField] private PlayerGroundDetector _groundDetector;
    [SerializeField] private PlayerCollisionSolver _collisionSolver;

    [SerializeField] private float _speed = 10f;
    [SerializeField] private float _reverseSpeed = 6f;
    [SerializeField] private float _rotationSpeed = 180f;

    [SerializeField] private float _maximumClimbAngle = 35f;
    [SerializeField] private float _slopeSpeedMultiplier = 0.5f;
    [SerializeField] private float _slideGravity = 12f;
    [SerializeField] private float _maximumSlideSpeed = 20f;

    private Vector3 _resetPosotion;
    private Quaternion _resetRotation;

    private Vector3 _inputDirection;
    private Quaternion _headingRotation;
    private Vector3 _slideVelocity;

    public Vector3 Velocity { get; private set; }
    public bool IsGrounded { get; private set; }
    public float Speed { get; private set; }

    private void Start()
    {
        _headingRotation = GetResolvedHeading(transform.rotation, Quaternion.identity);

        _resetPosotion = transform.position;
        _resetRotation = transform.rotation;

        GroundInfo ground = _groundDetector.Detect(transform.position, transform.rotation, Vector3.down);
        IsGrounded = ground.IsGrounded;
    }

    private void Update()
    {
        _inputDirection = _inputReader.Move;
    }

    private void FixedUpdate()
    {
        Vector2 input = _inputDirection;

        float driveSpeed = input.sqrMagnitude < MinimumMagnitude ? 0f : _speed;

        if (_inputReader.IsReverseHeld)
        {
            input = Vector2.zero;
            driveSpeed = -_reverseSpeed;
        }

        Move(input, driveSpeed, Time.fixedDeltaTime);
    }

    public void ResetPosition()
    {
        transform.SetPositionAndRotation(_resetPosotion, _resetRotation);

        _headingRotation = GetResolvedHeading(_resetRotation, Quaternion.identity);

        _slideVelocity = Vector3.zero;

        Velocity = Vector3.zero;
        Speed = 0f;

        IsGrounded = _groundDetector.Detect(_resetPosotion, _resetRotation, Vector3.down).IsGrounded;
    }

    private void Move(Vector2 input, float driveSpeed, float deltaTime)
    {
        Speed = 0f;
        Velocity = Vector3.zero;

        Vector3 currentPosition = transform.position;
        Quaternion currentRotation = transform.rotation;

        GroundInfo currentGround = _groundDetector.Detect(currentPosition, currentRotation, Vector3.down);

        IsGrounded = currentGround.IsGrounded;

        if (currentGround.IsGrounded == false)
        {
            _slideVelocity = Vector3.zero;
            return;
        }

        Quaternion desiredHeading = GetDesiredHeading(input, deltaTime);

        Vector3 candidateSlideVelocity = GetSlideVelocity(_slideVelocity, currentGround.Normal, deltaTime);

        //Vector3 driveVelocity = GetDriveVelocity(input, desiredHeading, currentGround.Normal);

        Vector3 driveVelocity = GetDriveVelocity(driveSpeed, desiredHeading, currentGround.Normal);

        Vector3 desiredVelocity = driveVelocity + _slideVelocity;

        if (desiredVelocity.sqrMagnitude < MinimumMagnitude)
        {
            _slideVelocity = candidateSlideVelocity;

            ApplyRotationOnly(currentPosition, currentRotation, currentGround, desiredHeading, deltaTime);

            return;
        }

        if (TryResolveGroundPose(currentPosition, currentRotation, desiredHeading, desiredVelocity * deltaTime, currentGround, deltaTime, out CollisionPose collisionPose, out GroundInfo desiredGround, out Vector3 requestedDisplacement) == false)
        {
            ApplyRotationOnly(currentPosition, currentRotation, currentGround, desiredHeading, deltaTime);

            return;
        }

        Vector3 finalSlideVelocity = candidateSlideVelocity;

        if (IsSteep(desiredGround.Normal))
        {
            //Vector3 slopeDriveVelocity = GetDriveVelocity(input, desiredHeading, desiredGround.Normal);

            Vector3 slopeDriveVelocity = GetDriveVelocity(driveSpeed, desiredHeading, desiredGround.Normal);

            Vector3 slopeSlideVelocity = Vector3.ProjectOnPlane(candidateSlideVelocity, desiredGround.Normal);

            slopeSlideVelocity = Vector3.ClampMagnitude(slopeSlideVelocity, _maximumSlideSpeed);

            Vector3 slopeVelocity = slopeDriveVelocity + slopeSlideVelocity;

            if ((slopeVelocity - desiredVelocity).sqrMagnitude > MinimumMagnitude)
            {
                if (TryResolveGroundPose(currentPosition, currentRotation, desiredHeading, slopeVelocity * deltaTime, currentGround, deltaTime, out collisionPose, out desiredGround, out requestedDisplacement) == false)
                {
                    ApplyRotationOnly(currentPosition, currentRotation, currentGround, desiredHeading, deltaTime);

                    return;
                }

                finalSlideVelocity = slopeSlideVelocity;
            }
        }

        transform.SetPositionAndRotation(collisionPose.Position, collisionPose.Rotation);

        _headingRotation = GetResolvedHeading(collisionPose.Rotation, _headingRotation);

        Velocity = (collisionPose.Position - currentPosition) / deltaTime;

        Speed = collisionPose.Movement.magnitude / deltaTime;

        IsGrounded = true;

        if (IsSteep(desiredGround.Normal))
        {
            Vector3 requestedVelocity = requestedDisplacement / deltaTime;
            Vector3 resolvedVelocity = collisionPose.Movement / deltaTime;

            _slideVelocity = ResolveSlideVelocity(finalSlideVelocity, requestedVelocity, resolvedVelocity, desiredGround.Normal);
        }
        else
        {
            _slideVelocity = Vector3.zero;
        }
    }

    private Quaternion GetDesiredHeading(Vector2 input, float deltaTime)
    {
        Vector3 inputDirection = new(input.x, 0f, input.y);

        if (inputDirection.sqrMagnitude < MinimumMagnitude)
        {
            return _headingRotation;
        }

        inputDirection.Normalize();

        Quaternion targetHeading = Quaternion.LookRotation(inputDirection, Vector3.up);

        return Quaternion.RotateTowards(_headingRotation, targetHeading, _rotationSpeed * deltaTime);
    }

    private Vector3 GetDriveVelocity(float driveSpeed, Quaternion heading, Vector3 groundNormal)
    {
        if (Mathf.Abs(driveSpeed) < MinimumMagnitude)
            return Vector3.zero;

        Vector3 direction = Vector3.ProjectOnPlane(heading * Vector3.forward, groundNormal);

        if (direction.sqrMagnitude < MinimumMagnitude)
            return Vector3.zero;

        direction.Normalize();

        Vector3 velocity = direction * driveSpeed;

        if (IsSteep(groundNormal) == false)
            return velocity;

        Vector3 downhill = Vector3.ProjectOnPlane(Vector3.down, groundNormal);

        if (downhill.sqrMagnitude < MinimumMagnitude)
        {
            return velocity;
        }

        downhill.Normalize();

        Vector3 uphill = -downhill;

        float uphillSpeed = Vector3.Dot(velocity, uphill);

        if (uphillSpeed <= 0f)
            return velocity;

        velocity -= uphill * uphillSpeed * _slopeSpeedMultiplier;

        return velocity;
    }

    private Vector3 GetSlideVelocity(Vector3 slideVelocity, Vector3 groundNormal, float deltaTime)
    {
        if (IsSteep(groundNormal) == false)
            return Vector3.zero;

        slideVelocity = Vector3.ProjectOnPlane(slideVelocity, groundNormal);

        Vector3 slopeGravity = Vector3.ProjectOnPlane(Vector3.down * _slideGravity, groundNormal);

        slideVelocity += slopeGravity * deltaTime;

        return Vector3.ClampMagnitude(slideVelocity, _maximumSlideSpeed);
    }

    private Vector3 ResolveSlideVelocity(Vector3 slideVelocity, Vector3 requestedVelocity, Vector3 resolvedVelocity, Vector3 groundNormal)
    {
        slideVelocity = Vector3.ProjectOnPlane(slideVelocity, groundNormal);

        if (slideVelocity.sqrMagnitude < MinimumMagnitude)
            return Vector3.zero;

        Vector3 slideDirection = slideVelocity.normalized;

        Vector3 blockedVelocity = requestedVelocity - resolvedVelocity;

        float blockedSlideSpeed = Vector3.Dot(blockedVelocity, slideDirection);

        if (blockedSlideSpeed > 0f)
        {
            float correction = Mathf.Min(blockedSlideSpeed, slideVelocity.magnitude);

            slideVelocity -= slideDirection * correction;
        }

        return Vector3.ClampMagnitude(slideVelocity, _maximumSlideSpeed);
    }

    private bool IsSteep(Vector3 normal)
    {
        return Vector3.Angle(normal, Vector3.up) > _maximumClimbAngle;
    }

    private bool TryGetGroundPose(Vector3 position, Quaternion currentRotation, Quaternion heading, GroundInfo referenceGround, float deltaTime, out Vector3 groundedPosition, out Quaternion groundedRotation, out GroundInfo ground)
    {
        Quaternion predictedTargetRotation = GetGroundRotation(heading, referenceGround.Normal);

        Quaternion predictedRotation = Quaternion.RotateTowards(currentRotation, predictedTargetRotation, _rotationSpeed * deltaTime);

        ground = _groundDetector.Detect(position, predictedRotation, Vector3.down);

        if (ground.IsGrounded == false)
        {
            groundedPosition = default;
            groundedRotation = default;

            return false;
        }

        Quaternion targetRotation = GetGroundRotation(heading, ground.Normal);

        groundedRotation = Quaternion.RotateTowards(currentRotation, targetRotation, _rotationSpeed * deltaTime);

        ground = _groundDetector.Detect(position, groundedRotation, Vector3.down);

        if (ground.IsGrounded == false)
        {
            groundedPosition = default;
            groundedRotation = default;

            return false;
        }

        groundedPosition = position + Vector3.down * ground.Offset;

        return true;
    }

    private void ApplyRotationOnly(Vector3 currentPosition, Quaternion currentRotation, GroundInfo currentGround, Quaternion desiredHeading, float deltaTime)
    {
        if (TryResolveGroundPose(currentPosition, currentRotation, desiredHeading, Vector3.zero, currentGround, deltaTime, out CollisionPose collisionPose, out _, out _) == false)
        {
            if (TryResolveGroundPose(currentPosition, currentRotation, _headingRotation, Vector3.zero, currentGround, deltaTime, out collisionPose, out _, out _) == false)
            {
                return;
            }
        }

        transform.SetPositionAndRotation(collisionPose.Position, collisionPose.Rotation);

        _headingRotation = GetResolvedHeading(collisionPose.Rotation, _headingRotation);

        Velocity = (collisionPose.Position - currentPosition) / deltaTime;
    }

    private Quaternion GetGroundRotation(Quaternion planarRotation, Vector3 groundNormal)
    {
        Vector3 forward = Vector3.ProjectOnPlane(planarRotation * Vector3.forward, groundNormal);

        if (forward.sqrMagnitude < MinimumMagnitude)
            return planarRotation;

        return Quaternion.LookRotation(forward.normalized, groundNormal);
    }

    private Quaternion GetPlanarRotation(Quaternion rotation)
    {
        Vector3 forward = Vector3.ProjectOnPlane(rotation * Vector3.forward, Vector3.up);

        if (forward.sqrMagnitude < MinimumMagnitude)
            return Quaternion.identity;

        return Quaternion.LookRotation(forward.normalized, Vector3.up);
    }

    private bool TryResolveGroundPose(Vector3 currentPosition, Quaternion currentRotation, Quaternion desiredHeading, Vector3 displacement, GroundInfo referenceGround, float deltaTime, out CollisionPose collisionPose, out GroundInfo ground, out Vector3 requestedDisplacement)
    {
        Vector3 candidatePosition = currentPosition + displacement;

        if (TryGetGroundPose(candidatePosition, currentRotation, desiredHeading, referenceGround, deltaTime, out Vector3 desiredPosition, out Quaternion desiredRotation, out ground) == false)
        {
            collisionPose = default;
            requestedDisplacement = Vector3.zero;

            return false;
        }

        requestedDisplacement = desiredPosition - currentPosition;

        collisionPose = _collisionSolver.ResolvePose(currentPosition, currentRotation, desiredRotation, requestedDisplacement);

        ground = _groundDetector.Detect(collisionPose.Position, collisionPose.Rotation, Vector3.down);

        return ground.IsGrounded;
    }

    private Quaternion GetResolvedHeading(Quaternion rotation, Quaternion fallback)
    {
        Vector3 forward = rotation * Vector3.forward;
        Vector3 up = rotation * Vector3.up;

        float verticalAlignment = Vector3.Dot(up, Vector3.up);

        if (Mathf.Abs(verticalAlignment) < MinimumMagnitude)
            return fallback;

        Vector3 heading = forward - up * (Vector3.Dot(forward, Vector3.up) / verticalAlignment);

        heading.y = 0f;

        if (heading.sqrMagnitude < MinimumMagnitude)
            return fallback;

        return Quaternion.LookRotation(heading.normalized, Vector3.up);
    }
}