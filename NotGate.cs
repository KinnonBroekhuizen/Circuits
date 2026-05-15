using Circuits.Properties;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    public class NotGate : Gate
    {
        /// <summary>
        /// initialises the not gate
        /// Not gates only have one input and one output pin
        /// </summary>
        /// <param name="x">x pos of not gate</param>
        /// <param name="y">y pos of not gate</param>
        public NotGate(int x, int y) 
        {
            //Add one input pin to the gate
            pins.Add(new Pin(this, true, 20));
            //add one output pin to the gate
            pins.Add(new Pin(this, false, 20));
            //moves gate and pins to specified location
            MoveTo(x, y);
        }

        /// <summary>
        /// Draws the not gate in the normal grey colour or red if it is selected
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            Image image = null;
            //Check if gate is selected
            if (selected)
            {
                image = Resources.NotGateRed;
            }
            else image = Resources.NotGate;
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
            pins[0].X = x - GAP + 1;
            pins[0].Y = y + HEIGHT / 2 + 6;
            pins[1].X = x + WIDTH + GAP /2;
            pins[1].Y = y + HEIGHT / 2 + 6;
        }

        /// <summary>
        /// evaulates not gate
        /// </summary>
        /// <returns>the opposite of the previous gates evaluation</returns>
        public override bool Evaluate()
        {
            if (pins[0].InputWire != null)//checks input pin has a wire attached
            {
                Gate gateA = pins[0].InputWire.FromPin.Owner;
                return !gateA.Evaluate();//reverses previous gate's result
            }
            else
            {
                Console.WriteLine("Error, gate is missing input wire");
                return false;//false if no input wire found
            }
        }
        /// <summary>
        /// Copies the original selected NotGate
        /// </summary>
        /// <returns>a copy of the original gate</returns>
        public override Gate Clone()
        {
            NotGate gateCopy = new NotGate(this.Left, this.Top) { Selected = false };
            return gateCopy;
        }
    }
}
