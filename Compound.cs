using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Circuits
{
    public class Compound : Gate
    {
        /// <summary>
        /// list of gates in the compound
        /// </summary>
        protected List<Gate> compoundGates;

        /// <summary>
        /// Constructs a new compund gate
        /// Initialises the list to store the gates in
        /// </summary>
        public Compound(int x, int y)
        {
            this.left = x;
            this.top = y;
            compoundGates = new List<Gate>();
        }

        /// <summary>
        /// gets the list of gates in the compound
        /// </summary>
        public List<Gate> Gates { get { return compoundGates; } }

        /// <summary>
        /// get or sets the selected value of the compound gate,
        /// if its selected, all of the gates in are selected, vice versa
        /// </summary>
        public override bool Selected
        {
            get => base.Selected;
            set
            {
                selected = value;
                if (selected == true)
                {
                    foreach (Gate gate in compoundGates)
                    {
                        gate.Selected = true;
                    }
                }
                else
                {
                    foreach (Gate gate in compoundGates)
                    {
                        gate.Selected = false;
                    }
                }
            }
        }

        /// <summary>
        /// adds gate to list of gates in the compound
        /// </summary>
        /// <param name="gate">gate to be added to the group</param>
        public void AddGate(Gate gate)
        {
            compoundGates.Add(gate);
            Console.WriteLine(gate + " is added to compound");//debug
            if (gate.Left < Left)//moves left position of compound if needs to move left
            {
                left = gate.Left;
            }
            if (gate.Top < Top)//moves top position of compound if needs to move top
            {
                top = gate.Top;
            }
            removalGates.Add(gate);
        }

        /// <summary>
        /// draws the compound group of gates
        /// </summary>
        /// <param name="paper"></param>
        public override void Draw(Graphics paper)
        {
            foreach (Gate gate in compoundGates)
            {
                gate.Draw(paper);
            }
        }

        /// <summary>
        /// moves around the entire compound gate group
        /// </summary>
        /// <param name="x">x pos of mouse to move group to</param>
        /// <param name="y">y pos of mouse to move group to</param>
        public override void MoveTo(int x, int y)
        {
            int leftToMoveBy = 0;//how far to move each gate x
            int topToMoveBy = 0; //how much to move each gate y
            leftToMoveBy = (x - this.Left); //difference in compound gate position and mouse position in x
            topToMoveBy = (y - this.Top);//and y
            foreach (Gate gate in compoundGates)
            {
                gate.MoveTo(gate.Left + leftToMoveBy, gate.Top + topToMoveBy); //moves each gate to new relative postition based on their original position and how much they are moving by
            }
            this.left = x;//moves compound gate to new mouse x position
            this.top = y; //and y pos
        }

        /// <summary>
        /// Evaluates logical output of compund gate based on the inputs and logical result of each gate in the compound
        /// </summary>
        /// <returns>logical result of compund gate,
        /// true for on/voltage, false for off/no voltage
        /// </returns>
        public override bool Evaluate()
        {
            foreach (Gate gate in compoundGates)
                gate.Evaluate();
            return false; //individual gates have their own evaulate method which runs as well, this doesn't do anything
        }

        /// <summary>
        /// Clones/copies the compound gate so it can be duplicated and used again
        /// </summary>
        /// <returns>gates to be copied</returns>
        public override Gate Clone()
        {
            Compound compoundCopy = new Compound(this.Top, this.Left) { Selected = false};
            foreach (Gate g in this.Gates)
            {
                compoundCopy.AddGate(g.Clone());//adds copies each individual gate in the original compound into the new compound to the exact same index position, needed in wires step
            }
            for (int i = 0; i < this.Gates.Count; i++)//Checks gate in the original compund for a wire connecting to it
            {
                foreach (Wire w in wiresList.ToList())//checks each wire in the list, (ToList() enumerates a temporary copy so that it can be added to without affecting the loop)
                {
                    if (this.Gates[i].Pins.Contains(w.FromPin) && this.Gates.Contains(w.ToPin.Owner))//The compound contains the gate the wire goes from and gate it goes to
                    {
                        int toPinGateIndex = this.Gates.IndexOf(w.ToPin.Owner); //gets list index of the gate it goes to in the compound list
                        int fromPinIndex = this.Gates[i].Pins.IndexOf(w.FromPin);//gets pin position in the from gate's list
                        int toPinIndex = this.Gates[toPinGateIndex].Pins.IndexOf(w.ToPin); //gets pin position in the to gate's list
                        Wire newWire = new Wire(compoundCopy.Gates[i].Pins[fromPinIndex], compoundCopy.Gates[toPinGateIndex].Pins[toPinIndex]);//creates a new wire for the new compound from the same pin in the new from gate and to the same pin in the new to gate
                        compoundCopy.Gates[toPinGateIndex].Pins[toPinIndex].InputWire = newWire; //sets input wire
                        wiresList.Add(newWire);//adds wire to list
                    }
                    else Console.WriteLine(w + "Wire not in group");//debug
                }
            }
            return compoundCopy;
        }
    }
}
