FeatureScript 3132;
import(path : "onshape/std/common.fs", version : "3132.0");

function mkBox(context is Context, id is Id, x1, x2, y1, y2, z1, z2)
{
fCuboid(context, id, { "corner1" : vector(min(x1, x2), min(y1, y2), min(z1, z2)) * inch, "corner2" : vector(max(x1, x2), max(y1, y2), max(z1, z2)) * inch });
}

function cyl(context is Context, id is Id, a is Vector, b is Vector, r)
{
fCylinder(context, id, { "bottomCenter" : a * inch, "topCenter" : b * inch, "radius" : r * inch });
}

function roundAll(context is Context, id is Id, body is Query, r)
{
opFillet(context, id, { "entities" : qOwnedByBody(body, EntityType.EDGE), "radius" : r * inch });
}

function nameIt(context is Context, q is Query, n is string, c is Color)
{
setProperty(context, { "entities" : q, "propertyType" : PropertyType.NAME, "value" : n });
setProperty(context, { "entities" : q, "propertyType" : PropertyType.APPEARANCE, "value" : c });
}

annotation { "Feature Type Name" : "Pull-out paper tray" }
export const paperTray = defineFeature(function(context is Context, id is Id, definition is map)
precondition
{
annotation { "Name" : "Pull-out distance" }
isLength(definition.travel, { (inch) : [0, 0, 9.25] } as LengthBoundSpec);
}
{
const xf = 0.16242683248923187 / 0.0254;
const yc = (0.5267173251748087 - 0.20353267482519155) / 2 / 0.0254;
const f = xf - 2.6875;
const s = definition.travel / inch;
const zc = -1.0625;
const tx = f + s;
const hw = 7.5;

mkBox(context, id + "trayOuter", tx - 13, tx, yc - hw, yc + hw, -2, -0.5);
mkBox(context, id + "trayCut", tx - 12.75, tx - 0.25, yc - (hw - 0.25), yc + (hw - 0.25), -1.75, -0.25);
opBoolean(context, id + "hollow", { "tools" : qCreatedBy(id + "trayCut", EntityType.BODY), "targets" : qCreatedBy(id + "trayOuter", EntityType.BODY), "operationType" : BooleanOperationType.SUBTRACTION });
mkBox(context, id + "lipL", tx - 13, tx, yc + (hw - 0.1), yc + (hw + 0.4375), -0.75, -0.5);
mkBox(context, id + "lipR", tx - 13, tx, yc - (hw + 0.4375), yc - (hw - 0.1), -0.75, -0.5);
mkBox(context, id + "panel", tx, tx + 0.5, yc - (hw + 1.0625), yc + (hw + 1.0625), -2, -0.125);
mkBox(context, id + "tab", tx - 13, tx - 12.75, yc - 1, yc + 1, -0.55, -0.125);
cyl(context, id + "postL", vector(tx + 0.4, yc + 2.75, zc), vector(tx + 2, yc + 2.75, zc), 0.375);
cyl(context, id + "postR", vector(tx + 0.4, yc - 2.75, zc), vector(tx + 2, yc - 2.75, zc), 0.375);
cyl(context, id + "bar", vector(tx + 2, yc - 3.5, zc), vector(tx + 2, yc + 3.5, zc), 0.4375);
opBoolean(context, id + "trayJoin", { "tools" : qUnion([qCreatedBy(id + "trayOuter", EntityType.BODY), qCreatedBy(id + "lipL", EntityType.BODY), qCreatedBy(id + "lipR", EntityType.BODY), qCreatedBy(id + "panel", EntityType.BODY), qCreatedBy(id + "tab", EntityType.BODY), qCreatedBy(id + "postL", EntityType.BODY), qCreatedBy(id + "postR", EntityType.BODY), qCreatedBy(id + "bar", EntityType.BODY)]), "operationType" : BooleanOperationType.UNION });
const trayBody = qContainsPoint(qCreatedBy(id, EntityType.BODY), vector(tx - 7, yc, -1.9) * inch);
try
{
roundAll(context, id + "rAll", trayBody, 0.12);
}
catch
{
roundAll(context, id + "rAll2", trayBody, 0.06);
}
nameIt(context, trayBody, "Paper Tray", color(0.85, 0.72, 0.52));

for (var side in [1, -1])
{
const rid = id + ("rail" ~ (side > 0 ? "L" : "R"));
const yi = yc + side * (hw + 0.0625);
mkBox(context, rid + "body", f - 14, f, yi, yi + side * 1, -1, 0);
mkBox(context, rid + "slot", f - 14.1, f + 0.1, yi - side * 0.1, yi + side * 0.5, -0.75, -0.4375);
var holes = [];
for (var k = 0; k < 3; k += 1)
{
const hx = f - 1.5 - k * 5.5;
cyl(context, rid + ("hole" ~ k), vector(hx, yi + side * 0.75, -1.1), vector(hx, yi + side * 0.75, 0.1), 0.085);
holes = append(holes, qCreatedBy(rid + ("hole" ~ k), EntityType.BODY));
}
opBoolean(context, rid + "cut", { "tools" : qUnion(append(holes, qCreatedBy(rid + "slot", EntityType.BODY))), "targets" : qCreatedBy(rid + "body", EntityType.BODY), "operationType" : BooleanOperationType.SUBTRACTION });
roundAll(context, rid + "round", qCreatedBy(rid + "body", EntityType.BODY), 0.04);
nameIt(context, qContainsPoint(qCreatedBy(id, EntityType.BODY), vector(f - 0.5, yi + side * 0.9, -0.2) * inch), side > 0 ? "Left Rail" : "Right Rail", color(0.25, 0.25, 0.28));
}

mkBox(context, id + "stop", f - 3.5, f - 2.5, yc - 1.5, yc + 1.5, -0.3, 0);
cyl(context, id + "sh1", vector(f - 3, yc + 1, -0.4), vector(f - 3, yc + 1, 0.1), 0.085);
cyl(context, id + "sh2", vector(f - 3, yc - 1, -0.4), vector(f - 3, yc - 1, 0.1), 0.085);
opBoolean(context, id + "stopCut", { "tools" : qUnion([qCreatedBy(id + "sh1", EntityType.BODY), qCreatedBy(id + "sh2", EntityType.BODY)]), "targets" : qCreatedBy(id + "stop", EntityType.BODY), "operationType" : BooleanOperationType.SUBTRACTION });
roundAll(context, id + "rStop", qCreatedBy(id + "stop", EntityType.BODY), 0.04);
nameIt(context, qContainsPoint(qCreatedBy(id, EntityType.BODY), vector(f - 2.6, yc, -0.15) * inch), "Stop Block", color(0.8, 0.2, 0.2));
});
