using System.Text.Json;
using Mehmansara.Models;

namespace Mehmansara.Dtos
{
    public class RoomDtos
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Info { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public bool IsReserved { get; set; }
        public List<string> Images { get; set; } = new();
        public List<RoomCommentDto> Comments { get; set; } = new();

        public RoomDtos(Room room)
        {
            Id = room.Id;
            Name = room.Name;
            Info = room.Info;
            Price = room.Price;
            IsReserved = room.IsReserved;

            if (!string.IsNullOrWhiteSpace(room.Images))
            {
                Images = JsonSerializer.Deserialize<List<string>>(room.Images) ?? new List<string>();
            }

            if (room.RoomComments != null)
            {
                Comments = room.RoomComments.Select(c => new RoomCommentDto
                {
                    Id = c.Id,
                    UserId = c.UserId,
                    UserFullName = $"{c.User?.Name} {c.User?.LastName}",
                    CommentText = c.CommentText,
                    CreatedAt = c.CreatedAt
                }).ToList();
            }
        }
    }
}
