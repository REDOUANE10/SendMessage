namespace MonApiCore.Model
{
    public class Unit
    {
        public int Id { get; set; }
        public string Name { get; set; } // Ex: "Pompiers Paris"
        public string Type { get; set; } // Ex: "Firefighter", "Police", "Ambulance"
        public ICollection<User> Members { get; set; }

    }
}