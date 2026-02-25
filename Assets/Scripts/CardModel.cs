
/// <summary>
/// Card model where we define properties of card
/// </summary>
public class CardModel 
{
    public int Id { get; }
    public string MatchId { get; }
    public string SpriteName { get; }
    public bool IsRevealed { get; private set; }
    public bool IsMatched { get; private set; }

    public CardModel(int id, string spriteName)
    {
        Id = id;
        MatchId = spriteName; // match by sprite
        SpriteName = spriteName;
        IsRevealed = false;
        IsMatched = false;
    }

    public void Reveal() => IsRevealed = true;
    public void Hide() => IsRevealed = false;
    public void SetMatched() { IsMatched = true; IsRevealed = true; }
}
