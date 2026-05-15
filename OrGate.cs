using Circuits.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    /// <summary>
    /// This class implements an OR gate with two inputs
    /// and one output.
    /// </summary>
    public class OrGate : Gate
    {
        /// <summary>
        /// Initialises the or Gate.
        /// </summary>
        /// <param name="x">The x position of the gate</param>
        /// <param name="y">The y position of the gate</param>
        public OrGate(int x, int y) 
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
            //Check if gate is selected
            if (selected)
            {
                image = Resources.OrGateRed;
            }
            else image = Resources.OrGate;
            //draws each pin
            foreach (Pin p in pins)
                p.Draw(paper);
            paper.DrawImage(image, Left, Top);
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
            pins[0].X = x - GAP / 2;
            pins[0].Y = y + HEIGHT / 3;
            pins[1].X = x - GAP / 2;
            pins[1].Y = y + HEIGHT;
            pins[2].X = x + WIDTH + GAP + 5;
            pins[2].Y = y + HEIGHT / 2 + 6;
        }

        /// <summary>
        /// Evaulates or gate logical result
        /// </summary>
        /// <returns>The Or value of the two previous gates</returns>
        public override bool Evaluate()
        {
            //variables to store logical result of previous gates
            //automatically set to false if no gate is found
            bool gateAResult = false;
            bool gateBResult = false;
            //Gets the two previous gates, and ors their result
            if (pins[0].InputWire != null)//checks input pin has a wire attached
            {
                Gate gateA = pins[0].InputWire.FromPin.Owner;
                gateAResult = gateA.Evaluate();
            }
            else
            {
                Console.WriteLine("Error, gate is missing input wire");
            }
            if (pins[1].InputWire != null)//checks input pin has a wire attached
            {
                Gate gateB = pins[1].InputWire.FromPin.Owner;
                gateBResult = gateB.Evaluate();
            }
            else
            {
                Console.WriteLine("Error, gate is missing input wire");
            }
            return gateAResult || gateBResult;
        }
        /// <summary>
        /// Copies the original selected ORGate
        /// </summary>
        /// <returns>a copy of the original gate</returns>
        public override Gate Clone()
        {
            OrGate gateCopy = new OrGate(this.Left, this.Top) { Selected = false };
            return gateCopy;
        }
    }
}
