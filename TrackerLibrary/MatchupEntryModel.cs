namespace TrackerLibrary;

public class MatchupEntryModel
{
    public TeamModel TeamCompeting { get; set; }
    public double Score { get; set; }
    /// <summary>
    /// What matchup this team came from as the winner.
    /// </summary>
    public MatchupModel ParentMatchup { get; set; }
}