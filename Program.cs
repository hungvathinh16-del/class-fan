using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices.ComTypes;
using System.Text;

namespace homeWork
{
    class Program
    {
        static void Main(string[] args)
        {
            Fan fan1 = new Fan();
            fan1.speed = 10;
            fan1.radius = 10;
            fan1.color = "Yellow";
            fan1.onoff = true;

            Fan fan2 = new Fan();
            fan2.speed = 5;
            fan2.radius = 5;
            fan2.color = "blue";
            fan2.onoff = false;

            Console.WriteLine(fan1);
            Console.WriteLine(fan2);
           
        }

        public class Fan
        {
            static int SLOW = 1;
            static int MEDIUM = 2;
            static int FAST = 3;

            private int Speed = SLOW;
            private bool On = false;
            private double Radius = 5;
            private string Color = "Blue";

            public int speed { get; set; } = SLOW;
            public bool onoff { get; set; } = false;
            public double radius { get; set; } = 5;
            public string color { get; set; } = "Blue";

            public Fan() { }
            public override string ToString()
            {
                if (onoff)
                {
                    return $"Speed : {this.speed}, Color : {this.color}, Radius : {this.radius}\n fan is on\n";
                }
                return $"Color : {this.color}, Radius : {this.radius}\n fan is off\n";
            }
        }
    }
}