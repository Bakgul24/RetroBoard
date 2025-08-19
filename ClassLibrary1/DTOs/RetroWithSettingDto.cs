
namespace Entity.DTOs
{
    public class RetroWithSettingDto
    {
        public string Name { get; set; }
        public string TeamId { get; set; }
        public RetroSettingDto[] Settings { get; set; }
    }
}
