namespace SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Aggregates;

public class PlayerState
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    
    public DateTime createdAt { get; private set; }
    public DateTime updatedAt { get; private set; }
    
    protected PlayerState()
    {
        Name = string.Empty;
    }
    
    protected  PlayerState(int id, string name)
    {
        Id = id;
        Name = name;
    }
}