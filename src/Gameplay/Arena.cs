using Godot;

namespace ChampionBoxing.Gameplay;

public partial class Arena : Node2D
{
    [Export] public float LeftBoundary { get; set; } = -400f;
    [Export] public float RightBoundary { get; set; } = 400f;
    [Export] public float FloorY { get; set; } = 0f;
    [Export] public float CeilingY { get; set; } = -400f;

    private Node2D _visuals;
    private CollisionShape2D _leftWall;
    private CollisionShape2D _rightWall;
    private CollisionShape2D _floor;
    private CollisionShape2D _ceiling;

    public override void _Ready()
    {
        CreateVisuals();
        CreateBoundaries();
    }

    private void CreateVisuals()
    {
        _visuals = new Node2D { Name = "Visuals" };
        AddChild(_visuals);

        // Ring floor
        var floorRect = new Rect2(LeftBoundary - 50, FloorY, RightBoundary - LeftBoundary + 100, 100);
        var floorColor = new Color(0.4f, 0.3f, 0.2f);
        var floorPolygon = new Polygon2D
        {
            Polygon = new Vector2[]
            {
                new(floorRect.Position.X, floorRect.Position.Y),
                new(floorRect.Position.X + floorRect.Size.X, floorRect.Position.Y),
                new(floorRect.Position.X + floorRect.Size.X, floorRect.Position.Y + floorRect.Size.Y),
                new(floorRect.Position.X, floorRect.Position.Y + floorRect.Size.Y)
            },
            Color = floorColor
        };
        _visuals.AddChild(floorPolygon);

        // Ring ropes
        for (int i = 0; i < 3; i++)
        {
            float ropeY = FloorY - 50 - i * 40;
            var rope = new Line2D
            {
                Points = new Vector2[]
                {
                    new(LeftBoundary - 30, ropeY),
                    new(RightBoundary + 30, ropeY)
                },
                DefaultColor = new Color(1f, 1f, 1f, 0.8f),
                Width = 4,
                RoundCaps = true
            };
            _visuals.AddChild(rope);
        }

        // Corner posts
        foreach (var x in new[] { LeftBoundary - 30, RightBoundary + 30 })
        {
            var post = new Polygon2D
            {
                Polygon = new Vector2[]
                {
                    new(x - 10, FloorY + 50),
                    new(x + 10, FloorY + 50),
                    new(x + 10, CeilingY - 50),
                    new(x - 10, CeilingY - 50)
                },
                Color = new Color(0.8f, 0.6f, 0.2f)
            };
            _visuals.AddChild(post);
        }

        // Center line
        var centerLine = new Line2D
        {
            Points = new Vector2[]
            {
                new(0, FloorY),
                new(0, FloorY - 100)
            },
            DefaultColor = new Color(1f, 1f, 1f, 0.5f),
            Width = 2,
            DashPattern = new float[] { 10, 10 }
        };
        _visuals.AddChild(centerLine);
    }

    private void CreateBoundaries()
    {
        var staticBody = new StaticBody2D { Name = "Boundaries" };
        AddChild(staticBody);

        _leftWall = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(20, CeilingY - FloorY + 200) },
            Position = new Vector2(LeftBoundary - 10, (FloorY + CeilingY) / 2)
        };
        staticBody.AddChild(_leftWall);

        _rightWall = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(20, CeilingY - FloorY + 200) },
            Position = new Vector2(RightBoundary + 10, (FloorY + CeilingY) / 2)
        };
        staticBody.AddChild(_rightWall);

        _floor = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(RightBoundary - LeftBoundary + 200, 20) },
            Position = new Vector2((LeftBoundary + RightBoundary) / 2, FloorY + 10)
        };
        staticBody.AddChild(_floor);

        _ceiling = new CollisionShape2D
        {
            Shape = new RectangleShape2D { Size = new Vector2(RightBoundary - LeftBoundary + 200, 20) },
            Position = new Vector2((LeftBoundary + RightBoundary) / 2, CeilingY - 10)
        };
        staticBody.AddChild(_ceiling);
    }

    public Vector2 GetRandomSpawnPosition(int playerIndex)
    {
        float x = playerIndex == 0
            ? LeftBoundary + 100
            : RightBoundary - 100;
        return new Vector2(x, FloorY - 50);
    }

    public bool IsPositionValid(Vector2 position)
    {
        return position.X > LeftBoundary && position.X < RightBoundary
            && position.Y > CeilingY && position.Y < FloorY + 50;
    }

    public void ClampPosition(ref Vector2 position, Vector2 size)
    {
        position.X = Mathf.Clamp(position.X, LeftBoundary + size.X / 2, RightBoundary - size.X / 2);
        position.Y = Mathf.Clamp(position.Y, CeilingY + size.Y / 2, FloorY - size.Y / 2);
    }
}