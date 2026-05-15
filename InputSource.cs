using Circuits.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    internal class InputSource : Gate
    {
        /// <summary>
        /// The on/off status for the input source
        /// true is high voltage
        /// false is low/zero voltage
        /// </summary>
        protected bool _voltageStatus;
        public InputSource(int x, int y)
        {
            VoltageStatus = false;
            //add output pin to input
            pins.Add(new Pin(this, false, 20));
            //moves input and pins to where the user chooses/clicks
            MoveTo(x, y);
        }
        /// <summary>
        /// gets and sets the voltage or on/off status of the input source
        /// </summary>
        public bool VoltageStatus
        {
            get {  return _voltageStatus; }
            set { _voltageStatus = value; }
        }

        /// <summary>
        /// overrides two update voltage status when selected
        /// </summary>
        public override bool Selected 
        {
            get { return selected; }
            set 
            { selected = value;
                if (selected == true)//checks if the input has been clicked/selected
                {
                    VoltageStatus = !VoltageStatus; //toggles voltage status when selected
                } 
            }

        }

        /// <summary>
        /// Draws the input source,
        /// Green colour means it is on/has high voltage
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Brush brush;//brush to draw the inner voltage box and outer selected box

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
                brush = Brushes.LightGreen;//voltage on colour
            }
            else brush = Brushes.DarkGray;
            //draw smaller voltage status box
            paper.FillRectangle(brush, Left + 5, Top + 5, WIDTH - 10, HEIGHT - 10);
        }

        /// <summary>
        /// Moves the input to the position specified.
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
            pins[0].X = x + WIDTH - 1;
            pins[0].Y = y + HEIGHT / 2;
        }

        /// <summary>
        /// Evaluate voltage status of input
        /// </summary>
        /// <returns>voltage of input</returns>
        public override bool Evaluate()
        {
            return VoltageStatus;
        }

        /// <summary>
        /// Copies the original selected Input Gate
        /// </summary>
        /// <returns>a copy of the original gate</returns>
        public override Gate Clone()
        {
            InputSource gateCopy = new InputSource(this.Left, this.Top) { Selected = false };
            return gateCopy;
        }
    }
}
