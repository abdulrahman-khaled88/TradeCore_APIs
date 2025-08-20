namespace TradeCore_APIs.DTOs.Users
{
    public class UserDto
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Status { get; set; }
        public DateOnly CreatedAt { get; set; }
    }
}
