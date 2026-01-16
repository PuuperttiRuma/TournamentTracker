namespace TrackerLibrary;

public class MatchupModel
{
    public List<MatchupEntryModel> Entries { get; set; } = new List<MatchupEntryModel>();
    public TeamModel Winner { get; set; }
    public int MatchUpRound { get; set; }
}