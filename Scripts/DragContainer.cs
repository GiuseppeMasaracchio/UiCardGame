using Godot;
using System;

public partial class DragContainer : Control
{
    private Card _currentCard = null;

    public override void _Ready()
    {
        GameManager.Instance.InitDragCotainer(this);
    }
    
}
