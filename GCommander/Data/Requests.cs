record RequestItem(string Name);
record HistoryOption(bool Forward);
record SortParams(
    int Column,
    bool Descending,
    bool? Subcolumn
);
