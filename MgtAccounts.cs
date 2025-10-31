public class MgtAccounts {
    private Dictionary<int, string> accountCodes = new Dictionary<int, string>();

    public MgtAccounts() {
        accountCodes.Add(105, "Donor funding");
        accountCodes.Add(110, "Members Contributions");
        accountCodes.Add(115, "Consulting Services");
        accountCodes.Add(120, "Conference Hall Hire");
        accountCodes.Add(125, "Vehicle Hire");
        accountCodes.Add(130, "Bank Interest");
        accountCodes.Add(135, "Rental Income");
        accountCodes.Add(140, "Loan repayment");
        accountCodes.Add(145, "Outsourcing Fee");
        accountCodes.Add(150, "Sale of products");
        accountCodes.Add(300, "Personnel - Salaries");
        accountCodes.Add(302, "Personnel - Training allowances");
        accountCodes.Add(305, "Personnel - Taxes");
        accountCodes.Add(310, "Personnel - CNPS");
        accountCodes.Add(320, "Institutional Support");
        accountCodes.Add(330, "Staff training");
        accountCodes.Add(405, "Transport - Taxis");
        accountCodes.Add(410, "Transport - Long distance");
        accountCodes.Add(415, "Transport - Fuel");
        accountCodes.Add(420, "Out station - Lodging");
        accountCodes.Add(425, "Out station - Feeding");
        accountCodes.Add(430, "Out station - Other");
        accountCodes.Add(440, "R&M - Office");
        accountCodes.Add(445, "R&M - Vehicles");
        accountCodes.Add(450, "R&M - ComAdder equipment");
        accountCodes.Add(460, "Activity - Hall rental");
        accountCodes.Add(465, "Activity - Feeding");
        accountCodes.Add(470, "Activity - Lodging");
        accountCodes.Add(475, "Activity - Transport");
        accountCodes.Add(480, "Activity - Documents");
        accountCodes.Add(485, "Activity - Printing");
        accountCodes.Add(490, "Activity - Stationary/materials");
        accountCodes.Add(495, "Activity - Resource people");
        accountCodes.Add(497, "Activity - Communication");
        accountCodes.Add(498, "Activity - Other Costs");
        accountCodes.Add(500, "Rent");
        accountCodes.Add(505, "Water");
        accountCodes.Add(510, "Electricity");
        accountCodes.Add(515, "Internet - office");
        accountCodes.Add(520, "Internet - cyber");
        accountCodes.Add(525, "Phone credit");
        accountCodes.Add(530, "Postage");
        accountCodes.Add(535, "Stationary");
        accountCodes.Add(540, "Photocopying");
        accountCodes.Add(545, "Office consumables");
        accountCodes.Add(555, "Documentation");
        accountCodes.Add(560, "Networking");
        accountCodes.Add(562, "Events & goodwill");
        accountCodes.Add(565, "Internal Control & Planning");
        accountCodes.Add(570, "Board Expenses");
        accountCodes.Add(572, "Supervision Allowance");
        accountCodes.Add(574, "Office Equipment");
        accountCodes.Add(575, "Audit");
        accountCodes.Add(580, "External evaluation");
        accountCodes.Add(585, "Bank Charges");
        accountCodes.Add(590, "Pre-financing");
        accountCodes.Add(5212, "Afriland First Bank");
        accountCodes.Add(5710, "Cash Box");
        accountCodes.Add(5213, "BGFI Bank");
    }

    public void addAccountCode(int code, String name){
        if(!accountCodes.ContainsKey(code)){
            accountCodes.Add(code, name);

        }
        else{
            Console.WriteLine("this code is already assigned");
        }
    }

    public void reassignAccountCodes(int code, String name){
        if(accountCodes.ContainsKey(code)){
            accountCodes.Add(code, name);
        }
        else{
            Console.WriteLine("this code isn't already assigned");
        }
    }
}