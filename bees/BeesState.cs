using Godot;
using System;

[GlobalClass]
public partial class BeesState : Node2D
{
    public static int NumBees = 500;

    [Export(PropertyHint.Range, "0,1000,")]  public float FriendRadius		{ get; set; }
    [Export(PropertyHint.Range, "0,500,")]   public float AvoidRadius		{ get; set; }
    [Export(PropertyHint.Range, "0,100,")]   public float MinVelocity		{ get; set; }
    [Export(PropertyHint.Range, "0,500,")]   public float MaxVelocity		{ get; set; }
    [Export(PropertyHint.Range, "0,50,")]    public float AlignmentFactor	{ get; set; }
    [Export(PropertyHint.Range, "0,50,")]    public float CohesionFactor	{ get; set; }
    [Export(PropertyHint.Range, "0,50,")]    public float SeparationFactor	{ get; set; }
    
    public static readonly int ImageSize = (int)Mathf.Ceil(Math.Sqrt((double)NumBees));
    
    private Vector2[] _beesPos = new Vector2[NumBees];
    private Vector2[] _beesVel = new Vector2[NumBees];
    private Image _beesData = new();
    private ImageTexture _beesDataTex = new();
    private GpuParticles2D _beesParticles = GD.Load<PackedScene>("res://bees/bees_particles_2d.tscn").Instantiate<GpuParticles2D>();
    ShaderMaterial _material = new();
    
    public override void _Ready()
    {
	_beesData = Image.CreateEmpty(ImageSize, ImageSize, false, Image.Format.Rgbah);
	_beesDataTex = ImageTexture.CreateFromImage(_beesData);	
	
	_GenerateBees();

	_beesParticles.Amount = NumBees;
	_InitParticles();
    }

    public override void _Process(double delta)
    {
	_UpdateTextureData();
	_UpdateBeesCPU();
    }

    private void _UpdateBeesCPU()
    {
	for (int i = 0; i < NumBees; i++)
	{
	    Vector2 currentPos = _beesPos[i];
	    Vector2 currentVel = _beesVel[i];
	    Vector2 avgVel = Vector2.Zero;
	    Vector2 midpoint = Vector2.Zero;
	    Vector2 separation = Vector2.Zero;
	    int numFriends = 0;
	    int numAvoids = 0;
	    
	    for (int j = 0; j < NumBees; j++)
	    {
		if (i == j) continue;

                Vector2 otherPos = _beesPos[j];
                Vector2 otherVel = _beesVel[j];
                float dist = currentPos.DistanceTo(otherPos);

                if (dist > FriendRadius) continue;

                numFriends += 1;
                avgVel += otherVel;
                midpoint += otherPos;
		
                if (dist > AvoidRadius) continue;

		numAvoids += 1;
                separation += currentPos - otherPos;
	    }

            if (numFriends != 0)
	    {
                currentVel += avgVel.Normalized() * AlignmentFactor;

                midpoint /= numFriends;
                currentVel += (midpoint - currentPos).Normalized() * CohesionFactor;		
	    }
	    
            if (numAvoids != 0) {
                currentVel += separation.Normalized() * SeparationFactor;

                float velMagnitude = currentVel.Length();
                velMagnitude = Mathf.Clamp(velMagnitude, MinVelocity, MaxVelocity);
                currentVel = currentVel.Normalized() * velMagnitude;		
	    }
	    
            currentPos = new Vector2(
		Mathf.Wrap(currentPos.X, 0, GetViewportRect().Size.X),
		Mathf.Wrap(currentPos.Y, 0, GetViewportRect().Size.Y)
	    );
	    currentPos += currentVel * (float)GetProcessDeltaTime();

	    
            _beesPos[i] = currentPos;
            _beesVel[i] = currentVel;
        }
    }
    
    private void _UpdateTextureData()	   
    {
	for (int i = 0; i < NumBees; i++)
	{
	    Vector2I pixelPos = new(i % ImageSize, i / ImageSize);
	    _beesData.SetPixelv(pixelPos, new Color(_beesPos[i].X, _beesPos[i].Y, _beesVel[i].Angle(), 0));
	}

	_beesDataTex.Update(_beesData);
    }
    
    
    private void _GenerateBees()
    {
	for (int i = 0; i < NumBees; i++)
	{
	    _beesPos[i] = new Vector2(GD.Randf(), GD.Randf()) * GetViewportRect().Size;
	    _beesVel[i] = new Vector2(GD.Randf(), GD.Randf()).Normalized() * MaxVelocity;
	}
    }
    
    private void _PrintBees() {
        for (int i = 0; i < NumBees; i++)
        {
	    GD.Print("Pos: ", _beesPos[i]);
	    GD.Print("Vel: ", _beesVel[i]);
	    GD.Print("-------------------");
	}
    }

    private void _InitParticles()
    {
        _material.Shader = GD.Load<Shader>("res://bees/bees_particles.gdshader");
        _beesParticles.ProcessMaterial = _material;
	_material.SetShaderParameter("bees_data", _beesDataTex);
	AddChild(_beesParticles);
    }
}
