namespace AccountManagement.DTOs
{
    public class CustomerDetailResponse
    {
        public Guid Id { get; set; }
        public required string Firstname { get; set; }
        public required string Lastname { get; set; }
        public required string Email { get; set; }
    }
}
