using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingOnPlace.Entities;

public class Student
{
    public string FIO;
    public string AverageGrade;
    public LearningForm LearningForm;
    public DateTime EnterDate;

    public Student(string fIO, string averageGrade, LearningForm learningForm, DateTime enterDate)
    {
        FIO = fIO;
        AverageGrade = averageGrade;
        LearningForm = learningForm;
        EnterDate = enterDate;
    }
}
