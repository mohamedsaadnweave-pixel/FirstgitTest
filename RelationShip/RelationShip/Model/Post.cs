namespace RelationShip.Model
{
    public class Post
    {
        public int PostID { get; set; }
        public string PostName { get; set; }
        public string Content { get; set; }

        public int getID { get; set; }
        public Blog Blog { get; set; }
    }
}
