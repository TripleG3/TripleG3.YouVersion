namespace TripleG3.YouVersion.Internal;

internal readonly record struct VerseOfDayCacheKey(DateOnly Date, int BibleId);