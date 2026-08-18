using UnityEngine;
using Unity.Collections;

public class ClockRender : MonoBehaviour
{
    public Material material;
    // position of the clock in normalized viewport coordinates
    // so [0.5, 0.5, 0] is the middle of the screen and [0,0,0] bottom left 
    public Vector3 mViewPortPosRatio;

    private Mesh mMesh;

    //used as temp vars to set the uvs
    private Vector2[] puc =  new Vector2[4];

    RenderParams mRp;
    Matrix4x4 mPos1;

    private Vector3 mViewPortPos;
    Vector3 mCpos;
    
    private Vector3[] vertices=  new Vector3[32];
    private Vector2[] uvs = new Vector2[32];

    public Vector3 mScale;
   
    [Tooltip("The row col of characters 0 to 9")]
    public int[,] charpos = new int[10,2];

    private int mHour;
    private int mHourCache;

    private int mMinute;
    private int mMinuteCache;

    private int mSecond;
    private int mSecondCache;

    private int mDay;

    const int SECONDS_PER_MINUTE = 60;
    const int SECONDS_PER_HOUR = 60 * SECONDS_PER_MINUTE;
    const int SECONDS_PER_DAY = 24 * SECONDS_PER_HOUR;
    const int MILLISECONDS_PER_DAY = 1000 * SECONDS_PER_DAY;

    // Assume the camera never moves
    void Start()
    {
        SetCharPos();

        MakeMesh();

        mRp = new RenderParams(material);

        SetCharRC(2, 1,2);
        SetCharRC(5, 1,2);
        SetCharRC(0, 3,0);
        SetCharRC(1, 3,1);
        SetCharRC(3, 3,2);
        SetCharRC(4, 3,3);
        SetCharRC(6, 2,0);
        SetCharRC(7, 2,1);

        mMesh.SetUVs(0, uvs);

        SetClockPos();
    }

    // in my game the camera doesnt move so this only needs to be set
    // when the screen changes size.
    void SetClockPos()
    {
        mViewPortPos.x = (float)Screen.width*mViewPortPosRatio.x;
        mViewPortPos.y = (float)Screen.height*mViewPortPosRatio.y;
        //mViewPortPos.z = ((float)Camera.main.nearClipPlane+(float)Camera.main.farClipPlane)/2.0f;
        mViewPortPos.z = 0;

        mCpos = Camera.main.ScreenToWorldPoint(mViewPortPos);
        mCpos.z = 10;

        mPos1 = Matrix4x4.TRS(mCpos, Quaternion.identity, mScale);
    }

    void Update()
    {
        Graphics.RenderMesh(mRp, mMesh, 0,mPos1);
    }

    // itime is in milliseconds!!!
     public bool SetHMS(long itime)
    {
        long stime = itime/1000;

        bool r = false;
        int day_num = (int)(stime / SECONDS_PER_DAY);

        if (day_num>mDay)
        {
            //SetDateTime(itime);
            //mDay = day_num;
            //r = true; 
        }
       
        int secondsRemaining = (int)(stime % SECONDS_PER_DAY);
        mHour =   secondsRemaining/SECONDS_PER_HOUR;
        mMinute = secondsRemaining/SECONDS_PER_MINUTE % SECONDS_PER_MINUTE;
        mSecond = secondsRemaining % SECONDS_PER_MINUTE;

        // only update the uvs if we change anything!
        if (SetTime())
        {
             mMesh.SetUVs(0, uvs);
        }

        return r;
    }

    public bool SetTime()
    {
       if (mHour!=mHourCache)
        {
            SetCharNum(0,mHour/10);
            SetCharNum(1,mHour%10);
            mHourCache=mHour;
        }

        if (mMinute!=mMinuteCache)
        {
            SetCharNum(3,mMinute/10);
            SetCharNum(4,mMinute%10);
            mMinuteCache=mMinute;
        }

        if (mSecondCache!=mSecond)
        {
            SetCharNum(6,mSecond/10);
            SetCharNum(7,mSecond%10);
            mSecondCache=mSecond;
            return true;
        }

        // nothing changed
        return false;
    }

    // the mash has 8 squares. HH:MM:DD
    void MakeMesh()
    {
        mMesh=new Mesh();
        mMesh.name="Clock";

        //squares do not share any edges
        //so each has 4 vertices.
        int ii;
        for (int i=0;i<8;i++)
        {   
            ii=i*4;
            vertices[ii]   = new Vector3( i, 0f,0);
            vertices[ii+1] = new Vector3( i+1, 0f,0);
            vertices[ii+2] = new Vector3( i+1, 1f,0);
            vertices[ii+3] = new Vector3( i, 1f,0);
        }

        mMesh.SetVertices(vertices);

        var triangles= new NativeArray<int>(6*8,Allocator.Temp);
        
        //
        int iv;
        for (int i=0;i<8;i++)
        {   
            ii=i*6;
            iv=i*4;
            triangles[ii]=iv;triangles[ii+1]=iv+3;triangles[ii+2]=iv+1;
            triangles[ii+3]=iv+3;triangles[ii+4]=iv+2;triangles[ii+5]=iv+1;
        }

        mMesh.SetIndices(triangles,MeshTopology.Triangles,0);
     
        puc[0].x=0;
        puc[0].y=0;
        puc[1].x=0.25f;
        puc[1].y=0;
        puc[2].x=0.25f;
        puc[2].y=0.25f;
        puc[3].x=0;
        puc[3].y=0.25f;

        for (int i=0;i<8;i++)
        {   
            ii=i*4;
            uvs[ii]   = puc[0];;
            uvs[ii+1] = puc[1];;
            uvs[ii+2] = puc[2];;
            uvs[ii+3] = puc[3];;
        }

        mMesh.SetUVs(0, uvs);

        //we dont actually bother with setting the normals with these.
        var normals = new NativeArray<Vector3>(8,Allocator.Temp);
        
        normals[0] = Vector3.up;
        normals[1] = Vector3.up;
        normals[2] = Vector3.up;
        normals[3] = Vector3.up;
        normals[4] = Vector3.up;
        normals[5] = Vector3.up;
        normals[6] = Vector3.up;
        normals[7] = Vector3.up;

        //mMesh.SetNormals(normals);
        mMesh.RecalculateNormals();

        mMesh.RecalculateBounds();
        triangles.Dispose();
        normals.Dispose();

        //uvs.Dispose();
    }

    /// <summary>
    /// pos is the character to set (0-8, not bounds chacked!)
    /// num is the character to show at that pos
    /// </summary>
    ///     
    ///     the layout of the texture atlas
    ///     0 1 2 3
    ///     4 5 6 7
    ///     8 9 : X
    ///     X X X X
    /// 
    void SetCharNum(int pos, int num)
    {
        int col= (int)charpos[num,0];
        int row= (int)charpos[num,1];
       
        int vstart = pos*4;
        float xstart=(float)col*.25f;
        float ystart=(float)row*.25f;

        puc[0].x=xstart;
        puc[0].y=ystart;

        puc[1].x=xstart+0.25f;
        puc[1].y=ystart;

        puc[2].x=xstart+0.25f;
        puc[2].y=ystart+0.25f;

        puc[3].x=xstart;
        puc[3].y=ystart+0.25f;

        uvs[vstart]   = puc[0];
        uvs[vstart+1] = puc[1];
        uvs[vstart+2] = puc[2];
        uvs[vstart+3] = puc[3];
    }

    void SetCharRC(int pos, int row,int col)
    {
        int vstart = pos*4;
        float xstart=(float)col*.25f;
        float ystart=(float)row*.25f;

        puc[0].x=xstart;
        puc[0].y=ystart;

        puc[1].x=xstart+0.25f;
        puc[1].y=ystart;

        puc[2].x=xstart+0.25f;
        puc[2].y=ystart+0.25f;

        puc[3].x=xstart;
        puc[3].y=ystart+0.25f;

        uvs[vstart]   = puc[0];
        uvs[vstart+1] = puc[1];
        uvs[vstart+2] = puc[2];
        uvs[vstart+3] = puc[3];
    }

    // the layout of the texture map.
    // 0 1 2 3
    // 4 5 6 7
    // 8 9 : X
    // X X X X
    void SetCharPos()
    {
        charpos[0,0]=0;
        charpos[0,1]=3;

        charpos[1,0]=1;
        charpos[1,1]=3;

        charpos[2,0]=2;
        charpos[2,1]=3;

        charpos[3,0]=3;
        charpos[3,1]=3;

        charpos[4,0]=0;
        charpos[4,1]=2;

        charpos[5,0]=1;
        charpos[5,1]=2;

        charpos[6,0]=2;
        charpos[6,1]=2;        
        
        charpos[7,0]=3;
        charpos[7,1]=2;        
        
        charpos[8,0]=0;
        charpos[8,1]=1;        
        
        charpos[9,0]=1;
        charpos[9,1]=1;
    }

}
