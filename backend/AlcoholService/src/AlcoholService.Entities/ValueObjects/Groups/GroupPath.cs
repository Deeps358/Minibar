namespace AlcoholService.Entities.ValueObjects.Groups
{
    public record GroupPath
    {
        public GroupPath()
        {
            // ef
        }

        public GroupPath(string path)
        {
            Value = path;
        }

        public string Value { get; } = null!;

        public static GroupPath Create(GroupPath? parentPath, GroupName name)
        {
            // логика формирования пути группы
            string path =
                parentPath != null
                ? $"{parentPath.Value}.{name.NameRus}"
                : $"{name.NameRus}";

            return new GroupPath(path);
        }

        public static GroupPath GetCurrent(string groupPath)
        {
            return new GroupPath(groupPath);
        }
    }
}