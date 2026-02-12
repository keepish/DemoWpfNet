namespace DemoWpfNet.Models
{
    public static class Core
    {
        private static Dem21Entities context;
        public static Dem21Entities Context => context ?? (context = new Dem21Entities());
    }
}
