class PhysicsProblem
{
    public int id;
    public string question;
    public string answer;
    public string difficulty;
    public int expectedTime; // in seconds
    public int actualTime; // gets filled in later, 0 until then

    public PhysicsProblem(int i, string q, string a, string d, int t)
    {
        id = i;
        question = q;
        answer = a;
        difficulty = d;
        expectedTime = t;
    }
}
