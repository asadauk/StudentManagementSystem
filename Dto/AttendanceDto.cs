namespace StudentManagementSystem.Dto
{
    public class AttendanceDto
    {
        public int Id { get; set; }
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }

    public class CreateAttendanceDto
    {
        public int StudentId { get; set; }
        public DateTime Date { get; set; }
        public bool IsPresent { get; set; }
    }
    public class AttendancePercentageDto
    {
        public int StudentId { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public double Percentage { get; set; }

    }

    public class MonthlyAttendanceReportDto
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public int Month { get; set; }      // 1 = Jan, 2 = Feb ...
        public int Year { get; set; }
        public int TotalDays { get; set; }
        public int PresentDays { get; set; }
        public double Percentage { get; set; }
        public List<AttendanceDto> Records { get; set; } = new List<AttendanceDto>();
    }
}
