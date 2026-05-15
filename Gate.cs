using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    public abstract class Gate : Form1
    {
        // width and height of the main part of the gate
        protected int WIDTH = 40;
        protected int HEIGHT = 40;

        // left is the left-hand edge of the main part of the gate.
        // So the input pins are further left than left.
        protected int left;

        // top is the top of the whole gate
        protected int top;

        // length of the connector legs sticking out left and right
        protected const int GAP = 20;

        /// <summary>
        /// This is the list of all the pins of this gate.
        /// An AND and OR gate always has two input pins (0 and 1)
        /// and one output pin (number 2).
        /// </summary>
        protected List<Pin> pins = new List<Pin>();
        //Has the gate been selected
        protected bool selected = false;

        /// <summary>
        /// Gets and sets whether the fate is selected or not.
        /// </summary>
        public virtual bool Selected
        {
            get { return selected; }
            set { selected = value; }
        }

        /// <summary>
        /// Gets the left hand edge of the gate.
        /// </summary>
        public int Left
        {
            get { return left; }
        }

        /// <summary>
        /// Gets the top edge of the gate.
        /// </summary>
        public int Top
        {
            get { return top; }
        }

        /// <summary>
        /// Gets the list of pins for the gate.
        /// </summary>
        public List<Pin> Pins
        {
            get { return pins; }
        }

        /// <summary>
        /// Checks if the gate has been clicked on.
        /// </summary>
        /// <param name="x">The x position of the mouse click</param>
        /// <param name="y">The y position of the mouse click</param>
        /// <returns>True if the mouse click position is inside the gate</returns>
        public bool IsMouseOn(int x, int y)
        {
            if (left <= x && x < left + WIDTH
                && top <= y && y < top + HEIGHT)
                return true;
            else
                return false;
        }

        /// <summary>
        /// Abstract class to draw gate based on selected or unselected colour
        /// </summary>
        /// <param name="paper"></param>
        public abstract void Draw(Graphics paper);

        /// <summary>
        /// Abstract method to move gate to specified location, relies on individual gates heights and widths
        /// </summary>
        /// <param name="x">x pos to move gate to</param>
        /// <param name="y">y pos to move gate to</param>
        public abstract void MoveTo(int x, int y);

        /// <summary>
        /// Evaluates the internal logical result of each gate
        /// Abstract as each gate has its own unique logical result
        /// </summary>
        /// <returns>logical/voltage result of each gate 
        /// true = high voltage, false = low/zero voltage
        /// </returns>
        public abstract bool Evaluate();

        /// <summary>
        /// copies selected gate and creates a new gate with the same layout
        /// </summary>
        public abstract Gate Clone();
    }
}
