namespace RelationShip.Model
{
    public class Blog
    {
        public int BlogID { get; set; }
        public string BlogName { get; set;}
        public List<Post> Posts { get; set; }
    }
}
