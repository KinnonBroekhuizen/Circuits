using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Circuits
{
    //1. Is it a better idea to fully document the Gate class or the AndGate
    //subclass? Can you inherit comments?
    // -As inherited methods can also inherit their XML comments, it is better to fully docuemnt the superclass Gate class, 
    //  rather than the ANDGate subclass because the methods will inherit the commments anyway to describe what they do
    //  if more specificity is required, such as if methods are overridden or further defined, this can be added into the subclass' comments

    //2. What is the advantage of making a method abstract in the superclass
    //rather than just writing a virtual method with no code in the body of
    //the method? Is there any disadvantage to an abstract method?
    // -Making a method abstract in the superclasses forces all subclasses to have an override method that does something.
    //  This means all subclasses will have their own unique version of that method, they will not be inheriting an empty virtual method.
    //  An abstract method forces each subclass to state its own logic
    //  However, abstract methods can lead to less flexibility, each subclass has to have their own definition, they can't inherit a base method that may be used in multiple subclasses.
    //  Can lead to duplicate code
    //  Creating abstract class also means the base class is abstract, which means it can't be instantiated/ an object of that class can't be created

    //3. If a class has an abstract method in it, does the class have to be
    //abstract?
    //  -Yes, if a class contains an abstract method, it must be declared as an abstract class, which means instances of it cannot be created

    //4. What would happen in your program if one of the gates added to your
    //Compound Gate is another Compound Gate? Is your design robust
    //enough to cope with this situation?
    // -my code allows for compounds to be made with compound gates in them.
    //  I use recursion of compounds when detecting selection and movement to mean an infinite amount of compounds could be added into compounds
    //  this means it can still run normally with compounds of compounds
    
    /// <summary>
    /// The main GUI for the COMPX102 digital circuits editor.
    /// This has a toolbar, containing buttons called buttonAnd, buttonOr, etc.
    /// The contents of the circuit are drawn directly onto the form.
    /// </summary>
    public partial class Form1 : Form
    {
        /// <summary>
        /// The (x,y) mouse position of the last MouseDown event.
        /// </summary>
        protected int startX, startY;

        /// <summary>
        /// If this is non-null, we are inserting a wire by
        /// dragging the mouse from startPin to some output Pin.
        /// </summary>
        protected Pin startPin = null;

        /// <summary>
        /// The (x,y) position of the current gate, just before we started dragging it.
        /// </summary>
        protected int currentX, currentY;

        /// <summary>
        /// The set of gates in the circuit
        /// </summary>
        protected List<Gate> gatesList = new List<Gate>();

        /// <summary>
        /// The set of connector wires in the circuit
        /// static so the original instance can be accessed by compounds when clone (for wire cloning)
        /// </summary>
        protected static List<Wire> wiresList = new List<Wire>();

        /// <summary>
        /// The currently selected gate, or null if no gate is selected.
        /// </summary>
        protected Gate current = null;

        /// <summary>
        /// The new gate that is about to be inserted into the circuit
        /// </summary>
        protected Gate newGate = null;

        /// <summary>
        /// The new compound to be inserted into the circuit
        /// </summary>
        protected Compound newCompound = null;

        /// <summary>
        /// A list of all compounds that have been created
        /// </summary>
        protected List<Compound> compoundsList = new List<Compound>();

        /// <summary>
        /// gates to be removed from gatesList when a gate is added to a compound
        /// </summary>
        protected static List<Gate> removalGates = new List<Gate>();
       
        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;
        }

        /// <summary>
        /// Finds the pin that is close to (x,y), or returns
        /// null if there are no pins close to the position.
        /// </summary>
        /// <param name="x"></param>
        /// <param name="y"></param>
        /// <returns>The pin that has been selected</returns>
        public Pin findPin(int x, int y)
        {
            foreach (Gate g in gatesList)
            {
                if (g is Compound)
                {
                    Compound tempC = (Compound)g;//temporary reference compound so compound properties can be found
                    Pin result = FindCompoundPinRecursive(x, y, tempC);
                    if (result != null)//ignores if no pin is found in the compound
                    {
                        return result;//pin found in the compound
                    }
                }
                foreach (Pin p in g.Pins)//if normal gate, compounds have no pins
                {
                    //checks which end of the pin to be looking for a click on, based on input or output
                    if (p.IsInput == true)
                    {
                        if (p.isMouseOn(x, y))
                            return p;
                    }
                    else
                    {
                        if (p.isMouseOn(x - 20, y))
                            return p;
                    }  
                }
            }
            return null;//no pin found
        }

        /// <summary>
        /// Finds the pin in a compound
        /// is recursive if there are compounds within compounds until a pin is found
        /// </summary>
        /// <param name="x">x mouse pos</param>
        /// <param name="y">y mous pos</param>
        /// <param name="c">compound looking in</param>
        /// <returns>Pin if found, or null if no pin is found</returns>
        public Pin FindCompoundPinRecursive(int x, int y, Compound c)
        {
            foreach (Gate cG in c.Gates)//goes through each gate in the compound
            {
                if (cG is Compound)//checks if new gate is also a compound, repeats search
                {
                    Compound tempC = (Compound)cG;
                    Pin result = FindCompoundPinRecursive(x, y, tempC);
                    if (result != null)
                    {
                        return result;
                    }
                }
                foreach (Pin p in cG.Pins)
                {
                    //checks which end of the pin to be looking for a click on, based on input or output
                    if (p.IsInput == true)
                    {
                        if (p.isMouseOn(x, y))
                            return p;
                    }
                    else
                    {
                        if (p.isMouseOn(x - 20, y))
                            return p;
                    }
                }
            }
            return null;//if no pin is found in recursive compounds
        }

        /// <summary>
        /// Handles all events when the mouse is moving.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (startPin != null)
            {
                Console.WriteLine("wire from " + startPin + " to " + e.X + "," + e.Y);
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();  // this will draw the line
            }
            else if (startX >= 0 && startY >= 0 && current != null)
            {
                Console.WriteLine("mouse move to " + e.X + "," + e.Y); 
                current.MoveTo(currentX + (e.X - startX), currentY + (e.Y - startY));
                this.Invalidate();
            }
            else if (newGate != null)
            {
                currentX = e.X;
                currentY = e.Y;
                this.Invalidate();
            }
        }

        /// <summary>
        /// Handles all events when the mouse button is released.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (startPin != null)
            {
                // see if we can insert a wire
                Pin endPin = findPin(e.X, e.Y);
                if (endPin != null)
                {
                    Console.WriteLine("Trying to connect " + startPin + " to " + endPin);
                    Pin input, output;
                    if (startPin.IsOutput)
                    {
                        input = endPin;
                        output = startPin;
                    }
                    else
                    {
                        input = startPin;
                        output = endPin;
                    }
                    if (input.IsInput && output.IsOutput)
                    {
                        if (input.InputWire == null)
                        {
                            Wire newWire = new Wire(output, input);
                            input.InputWire = newWire;
                            wiresList.Add(newWire);
                        }
                        else
                        {
                            MessageBox.Show("That input is already used.");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error: you must connect an output pin to an input pin.");
                    }
                }
                startPin = null;
                this.Invalidate();
            }
            // We have finished moving/dragging
            startX = -1;
            startY = -1;
            currentX = 0;
            currentY = 0;
        }

        /// <summary>
        /// This will create a new And gate.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonAnd_Click(object sender, EventArgs e)
        {
            newGate = new AndGate(0, 0);
        }

        /// <summary>
        /// Redraws all the graphics for the current circuit.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            //Draw all of the gates
            foreach (Gate g in gatesList)
            {
                g.Draw(e.Graphics);
            }
            //Draw all of the wires
            foreach (Wire w in wiresList)
            {
                w.Draw(e.Graphics);
            }

            if (startPin != null)
            {
                //checks which end of the pin to draw the line from
                if (startPin.IsOutput)
                {
                    e.Graphics.DrawLine(Pens.White,
                   startPin.X + 20, startPin.Y,
                   currentX, currentY);
                }
                else
                {
                    e.Graphics.DrawLine(Pens.White,
                    startPin.X, startPin.Y,
                    currentX, currentY);
                }
            }    
            if (newGate != null)
            {
                // show the gate that we are dragging into the circuit
                newGate.MoveTo(currentX, currentY);
                newGate.Draw(e.Graphics);
            }
        }

        /// <summary>
        /// Creates a new OrGate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonOr_Click(object sender, EventArgs e)
        {
            newGate = new OrGate(0, 0);
        }

        /// <summary>
        /// creates new NotGate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonNot_Click(object sender, EventArgs e)
        {
            newGate = new NotGate(0, 0);
        }

        /// <summary>
        /// creates new PadGate
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonPad_Click(object sender, EventArgs e)
        {
            newGate = new PadGate(0, 0);
        }

        /// <summary>
        /// creates new input source
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonInputSource_Click(object sender, EventArgs e)
        {
            newGate = new InputSource(0, 0);
        }

        /// <summary>
        /// creates new output lamp
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonOutputLamp_Click(object sender, EventArgs e)
        {
            newGate = new OutputLamp(0, 0);
        }
        
        /// <summary>
        /// evaluates result/outputs for all lamps
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonEvaulate_Click(object sender, EventArgs e)
        {
            foreach (Gate gate in gatesList)
            {
                if (gate is OutputLamp || gate is Compound)//runs through from the back, if a gate is a compound, it checks that as well in case it has an outputLamp to run from
                {
                    gate.Evaluate();
                }
            }
            Invalidate();
        }

        /// <summary>
        /// Clones/copies the selected gate
        /// if it is a compound, will also clone the gates in the compound
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonClone_Click(object sender, EventArgs e)
        {
            if (current != null)
            {
                newGate = current.Clone();
                if (current is Compound)
                {
                    Compound c = (Compound)newGate;
                    compoundsList.Add(c);
                } 
            }
            else MessageBox.Show("Error, no gate selected to copy");
        }

        /// <summary>
        /// Creates a new compound to add gates to
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonStartGroup_Click(object sender, EventArgs e)
        {
            if (newCompound == null)//prevents multiple compounds being created at once, prevents unexpected errors
            {
                newCompound = new Compound(this.Width, this.Height);
            }
            else MessageBox.Show("You are already creating a compound");
        }

        /// <summary>
        /// Stops creating a new compound gate, can no longer add gates to the compound
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void toolStripButtonEndGroup_Click(object sender, EventArgs e)
        {
            newGate = newCompound;
            if (newGate != null)//checks for human error if they have misclicked
            {
                compoundsList.Add(newCompound);//adds compound to list 
            }
            else
            {
                MessageBox.Show("There is no Compound currently being created");
            }
            foreach (Gate gate in removalGates)//removes all gates in the new compound from the gatesList
            {
                gatesList.Remove(gate);
                if (gate is Compound)
                {
                    Compound tempC = (Compound)gate;
                    compoundsList.Remove(tempC);//removes gate from list of compounds as well
                }
            }
            newCompound = null;//resets
            removalGates.Clear();
        }

        /// <summary>
        /// Handles events while the mouse button is pressed down.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (current == null)
            {
                // try to start adding a wire
                startPin = findPin(e.X, e.Y);
            }
            else if (current.IsMouseOn(e.X, e.Y))//if mouse down on normal gate
            {
                // start dragging the current object around
                startX = e.X;
                startY = e.Y;
                currentX = current.Left;
                currentY = current.Top;
            }
            else if (current is Compound)//if mouse down on a compound gate
            {
                MouseDownRecursionForCompound(e.X, e.Y, current);
            }
        }

        /// <summary>
        /// checks all gates in compound to see if mouse down is on any of those
        /// works recursively through nested compounds to see if mouse is on any subgates in a compound of compounds
        /// </summary>
        /// <param name="x">x mouse pos</param>
        /// <param name="y">y mouse pos</param>
        /// <param name="g">Compound gate that is being checked for mouse down on it</param>
        public void MouseDownRecursionForCompound(int x, int y, Gate g)
        {
            Compound tempC = (Compound)g; //temp copy of current compound
            foreach (Gate g2 in tempC.Gates)
            {
                if (g2.IsMouseOn(x, y))
                {
                    // start dragging the current object around
                    startX = x;
                    startY = y;
                    currentX = current.Left;
                    currentY = current.Top;
                    break;
                }
                else if (g2 is Compound)
                {
                    MouseDownRecursionForCompound(x, y, g2);//recursively goes through the compounds
                }
            }
        }

        /// <summary>
        /// Handles all events when a mouse is clicked in the form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            //Check if a gate is currently selected
            if (current != null)
            {
                //Unselect the selected gate
                current.Selected = false;
                foreach (Compound c in compoundsList)//checks all compounds that have been made to deselect it if a gate in it has been deselected
                {
                    if (c.Gates.Contains(current))
                    {
                        c.Selected = false;//deselects all gates in the compound
                    }
                }
                current = null;
                this.Invalidate();
            }
            // See if we are inserting a new gate
            if (newGate != null)
            {
                newGate.MoveTo(e.X, e.Y);
                gatesList.Add(newGate);
                newGate = null;
                this.Invalidate();
            }
            else
            {
                // search for the first gate under the mouse position
                foreach (Gate g in gatesList)
                {
                    if (g.IsMouseOn(e.X, e.Y))
                    {
                        g.Selected = true;
                        current = g;
                        //if we are currently adding to a compound gate
                        if (newCompound != null && !newCompound.Gates.Contains(g)) //and its not already in the compound
                        {
                            newCompound.AddGate(g);//adds selected gate to the compound
                        }
                        this.Invalidate();
                        break;
                    }
                    else if (g is Compound)
                    {
                        Compound tempC = (Compound)g;//super compound in compound of compounds
                        mouseClickCompoundRecursion(e.X, e.Y, g, tempC);
                    }
                }
            }
        }

        /// <summary>
        /// checks compound and any subsequent sub compounds in case any of their gates are the ones being selected
        /// </summary>
        /// <param name="x">x mouse pos</param>
        /// <param name="y">y mouse pos</param>
        /// <param name="g">Compound gate to be checked for click on</param>
        /// <param name="tempC">original reference to first compound so it can be selected</param>
        public void mouseClickCompoundRecursion(int x, int y, Gate g, Compound tempC)
        {
            Compound tempC2 = (Compound)g;
            foreach (Gate g2 in tempC2.Gates)
            {
                if (g2.IsMouseOn(x, y))//checks if mouse is on any gates in the subcompound
                {
                    tempC.Selected = true;//selects whole supercompound
                    current = tempC;
                    if (newCompound != null && !newCompound.Gates.Contains(tempC)) //and its not already in the compound
                    {
                        newCompound.AddGate(tempC);//adds selected gate to the compound
                    }
                    this.Invalidate();
                    break;
                }
                else if (g2 is Compound)//if subcompound gate is also compound, check the new sub sub compound and so on
                {
                    mouseClickCompoundRecursion(x, y, g2, tempC);
                }
            }
        }
    }
}
