using DIO;
using IO_Stepper;
using Master;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;
using VacuumHelperLib;
using static Master.CommonClass.StepperObjects;

namespace IO_Stepper
{
    public class ConveyorStepper
    {
        public string Name { get; set; }
        public int ForwardCommand { get; set; }
        public int ReverseCommand { get; set; }
        public int AlarmResetCommand { get; set; }
        public int AlarmSignal { get; set; }
    }

    public static class IO_Stepper_Config
    {
        public static List<ConveyorStepper> conveyorSteppers = new List<ConveyorStepper>();

        public static IO_Stepper_ErrorCodes errorCodes = new IO_Stepper_ErrorCodes
        {
            ForwardFailedEcode = (int)DIDO.ECode.IO_Stepper_ForwardFail,
            ReverseFailedEcode = (int)DIDO.ECode.IO_Stepper_ReverseFail,
            StopFailedEcode = (int)DIDO.ECode.IO_Stepper_StopFail,
            AlarmResetFailedEcode = (int)DIDO.ECode.IO_Stepper_AlarmResetFail
        };
        static IO_Stepper_Config()
        {
            LoadConvSteppersFromXml();
        }

        public static void LoadConvSteppersFromXml()
        {
            var doc = XDocument.Load(Path.Combine(Application.StartupPath, "Data", "ConveyorStepper.xml"));
            var convStepXml = doc.Descendants("Stepper").ToList();
           

            foreach (var x in convStepXml)
            {
                
                // Find the matching XML element by MotorName
                var elem = x.Attribute("MotorName")?.Value.Trim();

                ConveyorStepper stepper = new ConveyorStepper()
                {
                    Name = x.Attribute("MotorName")?.Value.Trim(),
                    ForwardCommand = (int)Enum.Parse(typeof(DIDO.EOutput), x.Attribute("ForwardCommand").Value),
                    ReverseCommand = (int)Enum.Parse(typeof(DIDO.EOutput), x.Attribute("ReverseCommand").Value),
                    AlarmResetCommand = (int)Enum.Parse(typeof(DIDO.EOutput), x.Attribute("AlarmResetCommand").Value),
                    AlarmSignal = (int)Enum.Parse(typeof(DIDO.EInput), x.Attribute("AlarmSignal").Value)
                };

                conveyorSteppers.Add(stepper);

            }




        }

    }
}

