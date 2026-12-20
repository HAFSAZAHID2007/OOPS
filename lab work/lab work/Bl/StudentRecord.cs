using System;
using System.Collections.Generic;
using System.Text;

namespace lab_work.Bl
{
    internal class StudentRecord
    {
        public int StudentId;
        public string Name;
        public double HighSchoolPercentage;
        public string DesiredProgram;
        public string Status;

    }
    public class ProgramRecord
    {
        public string ProgramName;
        public double MinPercentageRequired;
        public int AvailableSeats;
    }
    public class AdmissionRepository
    {
        private List<StudentRecord> studentDatabase = new List<StudentRecord>();
        private List <ProgramRecord> programDatabase = new List<ProgramRecord>();


  
    }
}
