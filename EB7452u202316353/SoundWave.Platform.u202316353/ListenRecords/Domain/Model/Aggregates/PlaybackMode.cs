namespace SoundWave.Platform.u202316353.ListenRecords.Domain.Model.Aggregates;

public class PlaybackMode
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    
    public DateTime createdAt { get; private set; }
    public DateTime updatedAt { get; private set; }
    
    protected  PlaybackMode()
    {
        Name = string.Empty;
    }

    public PlaybackMode(string name, int id)
    {
        Name = name;
        Id = id;
    }
}