using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    public class OutputLamp : Gate
    {/// <summary>
     /// The on/off status for the input source
     /// true is high voltage
     /// false is low/zero voltage
     /// </summary>
        protected bool _voltageStatus;
        public OutputLamp(int x, int y)
        {
            VoltageStatus = false;
            //add output pin to input
            pins.Add(new Pin(this, true, 20));
            //moves input and pins to where the user chooses/clicks
            MoveTo(x, y);
        }
        /// <summary>
        /// gets and sets the voltage status of the lamp
        /// </summary>
        public bool VoltageStatus
        {
            get { return _voltageStatus; }
            set { _voltageStatus = value; }
        }

        /// <summary>
        /// Draws the input source,
        /// Yellow colour means it is on/has high voltage
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Brush brush;//used to draw inner voltage box and outer selected box

            //draw pins
            foreach (Pin pin in pins)
                pin.Draw(paper);
            //checks selected status to draw correct colour
            if (Selected)
            {
                brush = Brushes.Red;//selected colour
            }
            else brush = Brushes.Black;
            //draw larger selected colour box
            paper.FillRectangle(brush, Left, Top, WIDTH, HEIGHT);
            //checks voltage status to draw correct colour
            if (VoltageStatus)
            {
                brush = Brushes.Yellow;//voltage on colour
            }
            else brush = Brushes.DarkGray;
            //draw smaller voltage status box
            paper.FillRectangle(brush, Left + 5, Top + 5, WIDTH - 10, HEIGHT - 10);
        }

        /// <summary>
        /// Moves the output to the position specified.
        /// </summary>
        /// <param name="x">The x position to move the gate to</param>
        /// <param name="y">The y position to move the gate to</param>
        public override void MoveTo(int x, int y)
        {
            //Debugging message
            Console.WriteLine("pins = " + pins.Count);
            //Set the position of the gate to the values passed in
            left = x;
            top = y;
            // must move the pins too
            pins[0].X = x - GAP;
            pins[0].Y = y + HEIGHT / 2;
        }

        /// <summary>
        /// Evaluates prvious gates result to output
        /// </summary>
        /// <returns>output of chain of gates</returns>
        public override bool Evaluate()
        {
            if (pins[0].InputWire != null)//checks input pin has a wire attached
            {
                Gate gateA = pins[0].InputWire.FromPin.Owner;
                VoltageStatus = gateA.Evaluate();
            }
            else
            {
                Console.WriteLine("Error, gate is missing input wire");
                VoltageStatus = false;//false if no input wire    
            }
            Console.WriteLine("Output is " + VoltageStatus.ToString());
            return VoltageStatus;
        }

        /// <summary>
        /// Copies the original selected Output lamp
        /// </summary>
        /// <returns>a copy of the original gate</returns>
        public override Gate Clone()
        {
            OutputLamp gateCopy = new OutputLamp(this.Left, this.Top) { Selected = false };
            return gateCopy;
        }
    }
}
