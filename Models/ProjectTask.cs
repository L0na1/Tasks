using System;
using System.Collections.Generic;
using System.Text;

namespace Задание_1._2.Models
{
    public class ProjectTask
    {
       public Guid Id {  get; set; }
       public Guid ProjectId {  get; set; }
       public string Title {  get; set; }
       public TaskStat Status {  get; set; }
       public Guid? AssignedEmployeeId {  get; set; }
       public Guid CreatedByManagerId {  get; set; }
        public string Description {  get; set; }
    }
}
