namespace MiniProjectA_WebAPI.Dto
{
    public class InventoryDto
    {
        public string? BookName { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int CheckedOutCopies   { get; set; }
    }
}
