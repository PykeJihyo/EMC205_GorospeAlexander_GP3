using UnityEngine;

// Title panel buttons. Each passes a different difficulty STRATEGY object.
public class TitleButtons : MonoBehaviour
{
    public void ChooseEasy() { GameManager.Instance.StartNewGame(new EasyDifficulty()); }
    public void ChooseMedium() { GameManager.Instance.StartNewGame(new MediumDifficulty()); }
    public void ChooseHard() { GameManager.Instance.StartNewGame(new HardDifficulty()); }
}