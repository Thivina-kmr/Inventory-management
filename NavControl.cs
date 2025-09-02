namespace inventroy_system
{
    internal class NavControl
    {
        List<UserControl> userControlList = new List<UserControl>();
        Panel panel;

        public NavControl(List<UserControl> userControlList, Panel panel)
        {
            this.userControlList = userControlList;
            this.panel = panel;
            AddUserControls();
        }

        private void AddUserControls()
        {
            for (int i = 0; i < userControlList.Count(); i++)
            {
                // set every UserControl's dock style to fill so that it will occupy the space inside the panel
                userControlList[i].Dock = DockStyle.Fill;
                // add all the UserControl inside the panel
                panel.Controls.Add(userControlList[i]);
            }
        }

        public void Display(int index)
        {
            if (index < userControlList.Count())
            {
                userControlList[index].BringToFront(); // display only the selected UserControl using index
            }
        }

        public UserControl GetDisplay(int index)
        {
            if (index < userControlList.Count())
            {
                return userControlList[index];
            }
            else
            {
                return null;
            }
        }
    }
}
