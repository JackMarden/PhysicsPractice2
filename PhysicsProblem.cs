class PhysicsProblem
{
    public int id;
    public string question;
    public string answer;
    public string difficulty;
    public int expectedTime; // in seconds

    public PhysicsProblem(int i, string q, string a, string d, int t)
    {
        id = i;
        question = q;
        answer = a;
        difficulty = d;
        expectedTime = t;
    }
}
