namespace PlumberQuest.Utils;

public class GameTimer
{
    private float _elapsed;
    private float _duration;
    public bool IsRunning { get; private set; }
    public bool IsFinished => _elapsed >= _duration;
    public float Elapsed => _elapsed;
    public float Remaining => System.Math.Max(0f, _duration - _elapsed);
    public float Normalized => _duration > 0 ? System.Math.Min(1f, _elapsed / _duration) : 1f;

    public GameTimer(float duration = 0f)
    {
        _duration = duration;
    }

    public void Start(float duration)
    {
        _duration = duration;
        _elapsed  = 0f;
        IsRunning = true;
    }

    public void Restart()
    {
        _elapsed  = 0f;
        IsRunning = true;
    }

    public void Stop()
    {
        IsRunning = false;
    }

    public void Update(float dt)
    {
        if (!IsRunning) return;
        _elapsed += dt;
        if (_elapsed >= _duration) IsRunning = false;
    }
}
