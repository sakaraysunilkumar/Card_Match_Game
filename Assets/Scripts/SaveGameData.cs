
using System.Collections.Generic;

/// <summary>
/// Game data model which can be easily scalable
/// </summary>
[System.Serializable]
public class SaveGameData 
{
    public int score;
    public int turns;
    public int bestScore;

    public List<SaveCardData> cards;
}
