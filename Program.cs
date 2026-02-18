//*****************************************************************************
//** 693. Binary Number with Alternating Bits                       leetcode **
//*****************************************************************************
//** On LeetCode we test each shifting light,
//** A number’s bits march left to right;
//** If neighbors match, the spell is done
//** If 1 and 0 dance, the truth has won.
//*****************************************************************************


bool hasAlternatingBits(int n) {
    int prev_rem = n % 2;
    n = n / 2;

    while (n > 0)
    {
        int rem = n % 2;

        if (rem == prev_rem)
        {
            return false;
        }

        n = n / 2;
        prev_rem = rem;
    }

    return true;
}