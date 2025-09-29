//*****************************************************************************
//** 1039. Minimum Score Triangulation of Polygon                   leetcode **
//*****************************************************************************
//** A polygon waits with edges tight,                                       **
//** Its triangles form by splitting right,                                  **
//** With lines drawn to find the way,                                       **
//** The minimum score keeps overflow at bay.                                **
//*****************************************************************************

int minScoreTriangulation(int* values, int valuesSize) {
    int hashbrown[101][101] = {0};

    for(int len = 2; len < valuesSize; len++)
    {
        for(int i = 0; i + len < valuesSize; i++)
        {
            int j = i + len;
            hashbrown[i][j] = INT_MAX;
            for(int k = i + 1; k < j; k++)
            {
                int cost = hashbrown[i][k] + hashbrown[k][j] + values[i] * values[j] * values[k];
                if (cost < hashbrown[i][j])
                {
                    hashbrown[i][j] = cost;
                }
            }
        }
    }

    return hashbrown[0][valuesSize - 1];
}