using UnityEngine;

public class MenuUI : MonoBehaviour
{
    public GameObject howToPanel;

    public void ToggleHowTo()
    {
        howToPanel.SetActive(!howToPanel.activeSelf);
    }
}