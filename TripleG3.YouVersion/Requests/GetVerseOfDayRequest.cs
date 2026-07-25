namespace TripleG3.YouVersion.Requests;

public sealed record GetVerseOfDayRequest(DateOnly? Date = null, int? BibleId = null);
