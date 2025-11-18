using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace l92
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public class F1Cars
        {
            public string carType { get; set; }        // тип боліда (Race, Aero, Hybrid…)
            public string carName { get; set; }        // назва боліда (RB19, SF23…)
            public string engineModel { get; set; }    // модель двигуна

            teamPrefix[] Prefixes;                    // допустимі коди команд
            F1Cars[] cars;                            // масив болідів

            public int Length;                        // довжина гаража
            public int ErrorCode;                     // код помилки (0,1,2)

            // ------------------------------
            //   Конструктор
            // ------------------------------
            public F1Cars(int size, string type, string name, string engine)
            {
                cars = new F1Cars[size];
                Length = size;

                setTeamPrefixes(); // заповнюємо довідник команд

                carType = type;
                carName = name;
                engineModel = engine;
            }

         
            //   Структура довідника команд
           
            struct teamPrefix
            {
                public string code;     // код команди
                public string teamName; // повна назва
            }

           
            //   Виведення інформації
           
            public override string ToString()
            {
                return "Болід " + carName + " Тип- " + carType + " двигун- " + engineModel;
            }
            //   Заповнення списку команд
 
            void setTeamPrefixes()
            {
                Prefixes = new teamPrefix[5];

                Prefixes[0].code = "RB"; Prefixes[0].teamName = "Red Bull Racing";
                Prefixes[1].code = "FE"; Prefixes[1].teamName = "Ferrari";
                Prefixes[2].code = "MC"; Prefixes[2].teamName = "McLaren";
                Prefixes[3].code = "AM"; Prefixes[3].teamName = "Aston Martin";
                Prefixes[4].code = "ME"; Prefixes[4].teamName = "Mercedes";
            }

      
            //   Перевірка правильності коду команди
            
            bool OkPrefix(string prefix)
            {
                for (int i = 0; i < Prefixes.Length; i++)
                {
                    if (Prefixes[i].code == prefix) return true;
                }
                return false;
            }

            
            //   Перевірка індексу
            
            bool OkIndex(int i)
            {
                return (i >= 0 && i < Length);
            }

            
            //             ІНДЕКСАТОР
           
            public F1Cars this[int index]
            {
                get
                {
                    if (OkIndex(index))
                    {
                        ErrorCode = 0;
                        return cars[index];
                    }
                    else
                    {
                        ErrorCode = 1;
                        return null;
                    }
                }
                set
                {
                    // помилка індексу
                    if (!OkIndex(index))
                    {
                        ErrorCode = 1;
                        return;
                    }

                    // помилка коду команди
                    if (!OkPrefix(value.carName.Substring(0, 2)))
                    {
                        ErrorCode = 2;
                        return;
                    }

                    // успіх
                    cars[index] = value;
                    ErrorCode = 0;
                }
            }
        }

    

        private void button1_Click(object sender, EventArgs e)
        {
            // Створимо гараж на 5 болідів
            F1Cars Garage = new F1Cars(5, "Race", "RB19", "Honda");

            // Створюємо по одному боліду на команду
            F1Cars car1 = new F1Cars(1, "Aero", "RB19", "Honda");
            F1Cars car2 = new F1Cars(1, "Race", "FE23", "Ferrari");
            F1Cars car3 = new F1Cars(1, "Hybrid", "MC36", "Mercedes");
            F1Cars car4 = new F1Cars(1, "Race", "AMR23", "Mercedes");
            F1Cars car5 = new F1Cars(1, "Race", "ME11", "Mercedes");

            // НЕправильний болід (команда не існує → помилка 2)
            F1Cars badCar = new F1Cars(1, "Race", "XX99", "Unknown");

            string msg = "";

            Garage[0] = car1;
            msg += $"\n 1 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {car1.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            Garage[1] = car2;
            msg += $"\n 2 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {car2.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            Garage[2] = car3;
            msg += $"\n 3 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {car3.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            Garage[3] = car4;
            msg += $"\n 4 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {car4.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            Garage[4] = car5;
            msg += $"\n 5 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {car5.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            Garage[4] = badCar;
            msg += $"\n 6 Болід {(Garage.ErrorCode == 0 ? "додано" : "не додано")} {badCar.carName} {(Garage.ErrorCode != 0 ? "код помилки -" + Garage.ErrorCode : "")}";

            label1.Text = msg;

            //   Виводимо додані боліди
        
            string info = "";
            for (int i = 0; i < Garage.Length; i++)
            {
                if (Garage[i] != null)
                {
                    info += "\n " + Garage[i].ToString();
                }
            }

            label2.Text = info;
        }
    }
}
