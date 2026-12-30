// Project a tubular trefoil and draw its facets from back to front.
(() => {
    const canvas = document.querySelector('#knot');
    const ctx = canvas.getContext('2d');
    if (!ctx) return;
    const { sin, cos, PI, hypot } = Math;
    const center = t => [sin(t) + 2*sin(2*t), cos(t) - 2*cos(2*t), -sin(3*t)];
    const rings = 168, sides = 28;
    const mesh = Array.from({length: rings}, (_, i) => {
        const t = i * 2 * PI / rings;
        const [x,y,z] = center(t);
        const [dx,dy,dz] = center(t + .001).map((v,k) => v - [x,y,z][k]);
        const h = hypot(dx,dy), len = hypot(h,dz);
        return Array.from({length: sides}, (_, j) => {
            const a = j * 2 * PI / sides;
            const r = .64 * cos(a), s = .64 * sin(a);
            return [x-r*dy/h-s*dx*dz/(h*len), y+r*dx/h-s*dy*dz/(h*len), z+s*h/len];
        });
    });

    function draw(angle) {
        const grid = mesh.map(ring => ring.map(([x,y,z]) => {
            const u = x*cos(angle) - z*sin(angle);
            const depth = z*cos(angle) + x*sin(angle);
            return [500 + 136*(u*.94-y*.34), 480 + 136*(u*.34+y*.94), depth];
        }));
        const faces = [];
        grid.forEach((row,i) => row.forEach((p,j) => {
            const next = grid[(i+1)%rings], k = (j+1)%sides;
            const points = [p, row[k], next[k], next[j]];
            faces.push({points, depth: points.reduce((sum,v) => sum+v[2],0)/4});
        }));
        ctx.clearRect(0,0,1000,1000);
        ctx.lineWidth = 1.65;
        ctx.lineJoin = 'round';
        for (const {points,depth} of faces.sort((a,b) => a.depth-b.depth)) {
            const light = (depth+1.65)/3.3;
            ctx.fillStyle = `hsl(349 80% ${4+light**3*16}%)`;
            ctx.strokeStyle = `hsl(351 100% ${12+light**2*64}%)`;
            ctx.beginPath();
            for (const [x,y] of points) ctx.lineTo(x,y);
            ctx.closePath();
            ctx.fill();
            ctx.stroke();
        }
    }
    draw(.36);
})();
