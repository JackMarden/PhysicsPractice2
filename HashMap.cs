using System;

class Node
{
    public PhysicsProblem data;
    public Node next;

    public Node(PhysicsProblem p)
    {
        data = p;
        next = null;
    }
}

class HashMap
{
    Node[] buckets = new Node[5];

    int Hash(int id)
    {
        // 101 -> 1, 105 -> 0, etc
        return id % 5;
    }

    public void Insert(PhysicsProblem p)
    {
        int index = Hash(p.id);
        Node n = new Node(p);

        if (buckets[index] == null)
        {
            buckets[index] = n;
            return;
        }

        // bucket's taken so walk the chain till the end
        // (and bail if this id is already in here)
        Node current = buckets[index];
        while (true)
        {
            if (current.data.id == p.id)
            {
                Console.WriteLine("ID " + p.id + " already exists, not adding it");
                return;
            }
            if (current.next == null)
            {
                break;
            }
            current = current.next;
        }
        current.next = n;
    }

    public PhysicsProblem Get(int id)
    {
        int index = Hash(id);
        Node current = buckets[index];

        while (current != null)
        {
            if (current.data.id == id)
            {
                return current.data;
            }
            current = current.next;
        }

        // looked through the whole chain, it's not here
        return null;
    }
}
