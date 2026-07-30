namespace TicTactToeOnline.Exceptions;

public class SquareIsTakenException(string text) : Exception(text);