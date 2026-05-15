using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// This class implements an AND gate with two inputs
    /// and one output.
    /// </summary>
    public class AndGate : Gate
    {
        /// <summary>
        /// Initialises the and Gate.
        /// </summary>
        /// <param name="x">The x position of the gate</param>
        /// <param name="y">The y position of the gate</param>
        public AndGate(int x, int y)
        {
            //Add the two input pins to the gate
            pins.Add(new Pin(this, true, 20));
            pins.Add(new Pin(this, true, 20));
            //Add the output pin to the gate
            pins.Add(new Pin(this, false, 20));
            //move the gate and the pins to the position passed in
            MoveTo(x, y);
        }

        /// <summary>
        /// Draws the gate in the normal colour or in the selected colour.
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Image image = null;
            //Check if the gate has been selected and sets correct image
            if (selected)
            {
                image = Properties.Resources.AndGateRed;
            }
            else
            {
                image = Properties.Resources.AndGate;
            }
            //Draw each of the pins
            foreach (Pin p in pins)
                p.Draw(paper);
            //Note: You can also use the images that have been imported into the project if you wish,
            //      using the code below.  You will need to space the pins out a bit more in the constructor.
            //      There are provided images for the other gates and selected versions of the gates as well.
            paper.DrawImage(image,Left,Top);
        }

        /// <summary>
        /// Moves the gate to the position specified.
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
            pins[0].X = x - GAP + 1;
            pins[0].Y = y + HEIGHT / 3;
            pins[1].X = x - GAP + 1;
            pins[1].Y = y + HEIGHT;
            pins[2].X = x + WIDTH + GAP / 2;
            pins[2].Y = y + HEIGHT / 2 + 6;
        }

        /// <summary>
        /// Evaluates logic of And Gate
        /// </summary>
        /// <returns>locial result of the two inputs</returns>
        public override bool Evaluate()
        {
            //gets the logical result of the two previous gates, and checks they are both true

            if (pins[0].InputWire != null && pins[1].InputWire != null)//checks input pins have a wire attached
            {
                Gate gateA = pins[0].InputWire.FromPin.Owner;
                Gate gateB = pins[1].InputWire.FromPin.Owner;
                return gateA.Evaluate() && gateB.Evaluate();
            }
            else
            {
                Console.WriteLine("Error, gate is missing input wire");
                return false;//false if no input wire found
            }
        }
        
        /// <summary>
        /// Copies the original selected AndGate
        /// </summary>
        /// <returns>a copy of the original gate</returns>
        public override Gate Clone()
        {
            AndGate gateCopy = new AndGate(this.Left, this.Top) { Selected = false};
            return gateCopy;
        }
    }
}
