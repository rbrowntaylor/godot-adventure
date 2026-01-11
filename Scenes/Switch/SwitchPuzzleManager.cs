using Godot;
using System;

public partial class SwitchPuzzleManager : Marker2D
{
	[Signal]
	public delegate void PuzzleSolvedEventHandler();
	[Signal]
	public delegate void PuzzleFailedEventHandler();

	[Export]
	private int _targetScore;

	private int _score = 0;

	public void _IncreaseScore()
	{
		_score += 1;

		if (_score >= _targetScore)
			EmitSignal(SignalName.PuzzleSolved);	
	}

	public void _DecreaseScore()
	{
		_score -= 1;

		if (_score < _targetScore)
			EmitSignal(SignalName.PuzzleFailed);	
	}
}
