using System;

// Example without Observer
public class DirectInteraction
{
    private readonly GameUI ui = new GameUI();
    private readonly GameLogger logger = new GameLogger();

    public void PickUpItem(string item)
    {
        string message = "Player picked up: " + item;

        // Direct calls to concrete objects
        ui.UpdateUI(message);
        logger.UpdateUI(message);
    }
}