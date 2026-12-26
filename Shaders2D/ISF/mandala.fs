/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Generator"
  ],
  "CREDIT": "FrameSpace",
  "DESCRIPTION": "A stained glass rose window of turning lancets, roundels and tracery. Amount chooses 8 to 16 spokes in pairs.",
  "INPUTS": [
    {
      "NAME": "fsScale",
      "TYPE": "float",
      "MIN": 0.25,
      "MAX": 4,
      "DEFAULT": 1
    },
    {
      "NAME": "fsAmount",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 1,
      "DEFAULT": 0.84
    },
    {
      "NAME": "fsRate",
      "TYPE": "float",
      "MIN": -2,
      "MAX": 2,
      "DEFAULT": 0.69
    },
    {
      "NAME": "fsAngle",
      "TYPE": "float",
      "MIN": -180,
      "MAX": 180,
      "DEFAULT": 0
    },
    {
      "NAME": "fsVariation",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 9999,
      "DEFAULT": 71
    },
    {
      "NAME": "fsShadow",
      "TYPE": "color",
      "DEFAULT": [
        0.03529,
        0.07451,
        0.18431,
        1
      ]
    },
    {
      "NAME": "fsMid",
      "TYPE": "color",
      "DEFAULT": [
        0.14118,
        0.27059,
        0.67451,
        1
      ]
    },
    {
      "NAME": "fsLight",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.45098,
        0.32549,
        1
      ]
    },
    {
      "NAME": "fsPaper",
      "TYPE": "color",
      "DEFAULT": [
        1,
        0.92941,
        0.8,
        1
      ]
    }
  ]
}*/
// FrameSpace • mandala • fragment pass
#define S fsScale
#define K fsAmount
#define T (TIME * fsRate)
#define seed (fsVariation * 0.0713)
#define depth fsHeight
#define c0 fsShadow.rgb
#define c1 fsMid.rgb
#define c2 fsLight.rgb
#define c3 fsPaper.rgb

float sat(float x){return clamp(x,0.,1.);}
float lum(vec3 c){return dot(c,vec3(.27,.59,.14));}
float energy(vec3 c){return max(c.r,max(c.g,c.b));}
float val(vec3 c){return .65*lum(c)+.35*energy(c);}
vec2 perp(vec2 v){return vec2(-v.y,v.x);}
vec2 dir(float a){return vec2(cos(a),sin(a));}
mat2 rot(float a){vec2 r=dir(a);return mat2(r,perp(r));}
vec2 unit(vec2 v){return v*inversesqrt(.000001+dot(v,v));}
float hash(vec2 z){
 vec3 w=fract(z.xyx*vec3(.1031,.103,.0973));
 w+=dot(w,w.yxz+33.33);return fract((w.x+w.y)*w.z);
}
vec2 rnd(vec2 p){return vec2(hash(p),hash(p+vec2(49.57,8.21)));}
float noise(vec2 p){
 vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
 return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);
}
float fbm(vec2 p){
 float f=0.;
 for(int j=0;j<5;j++){
  f+=noise(p)*exp2(-float(j+1));p=mat2(1.56,-1.37,1.37,1.56)*p+vec2(7.2,4.8);
 }
 return f;
}
vec2 tide(vec2 x,float t){
 vec2 z=x+vec2(.157*t,-.22*t);
 vec2 n=vec2(noise(z+.28*t),noise(z.yx+5.3))-.5;
 return n+.36*(vec2(noise(z*2.6+2.*n+2.),noise(z*3.17-1.5*n))-.5);
}
vec3 ramp(float u){
 u=sat(u);
 return mix(mix(c0,c1,smoothstep(.015,.425,u)),mix(c2,c3,smoothstep(.66,.99,u)),smoothstep(.33,.77,u));
}
vec3 A(vec2 v){return vec3(0.0);}
vec3 B(vec2 v){return vec3(0.0);}
float V(vec2 v){return val(A(v));}
vec2 surfaceSlope(vec2 v,vec2 pitch){
 vec2 dx=vec2(pitch.x,0.),dy=vec2(0.,pitch.y);
 return vec2(val(A(v+dx))-val(A(v-dx)),val(A(v+dy))-val(A(v-dy)));
}
vec3 diffuseInk(vec2 v,vec2 r){
 vec3 pigment=.2*A(v);
 for(int j=0;j<8;++j){
   float z=float(j);
   pigment+=.1*A(v+r*dir(2.4*z)*sqrt(.12+z*.11));
 }
 return pigment;
}
void main(){
 vec2 u=vec2(isf_FragNormCoord.x,1.-isf_FragNormCoord.y);
 vec2 px=1./RENDERSIZE, metric=vec2(RENDERSIZE.x/RENDERSIZE.y,1.);
 float ang=radians(fsAngle);
 vec2 p=rot(-ang)*((u-.5)*metric)/S;
 vec2 q=p+vec2(seed,seed*.719);
 vec3 a=A(u),b=B(u);
 float x=val(a),y=val(b);
 vec3 c=vec3(0.);
 
 float t=.23*T+.4*seed;
 float r=length(p),phi=atan(p.y,p.x+.0000002);
 float aa=min(.012,.73*px.y/S);
 float rays=8.+2.*floor(4.99*K);
 float arc=6.2831853/rays;
 float turn=phi-.27*t-.086*sin(.71*t);
 float theta=mod(turn+.5*arc,arc)-.5*arc;
 float tint=.5+.5*sin(3.*phi+1.3*t+9.*r);
 c=mix(c0,c1,.14*(1.-smoothstep(.42,.49,r)));
 // Opposing circle arcs meet at the two tips of each Gothic window.
 vec2 v=dir(theta)*r;
 vec2 g=vec2(v.x-.247,abs(v.y)*rays/14.);
 float ld=length(g+vec2(0.,.16))-.207;
 vec3 pane=mix(c1,c2,smoothstep(.02,.92,.5*tint+.5*sat(3.7*r)));
 float lead=min(abs(ld+.019),abs(ld+.036));
 vec3 glass=mix(pane,mix(c0,pane,.45),1.-smoothstep(.002-aa,.002+aa,lead));
 glass=mix(glass,c3,1.-smoothstep(.002-aa,.002+aa,abs(v.y)));
 c=mix(c,glass,1.-smoothstep(-aa,aa,ld));
 c=mix(c,c3,1.-smoothstep(.0016-aa,.0016+aa,abs(ld)));
 float eye=length(v-vec2(.239,0.));
 c=mix(c,c0,1.-smoothstep(.028-aa,.028+aa,eye));
 c=mix(c,c3,1.-smoothstep(.019-aa,.019+aa,eye));
 c=mix(c,c1,1.-smoothstep(.012-aa,.012+aa,eye));
 // Smaller roundels turn independently of the lancets.
 float h=mod(phi+.19*t,.5*arc)-.25*arc;
 float bead=length(r*dir(h)-vec2(.409,0.));
 float rad=min(.041,.197*arc);
 vec3 beadTint=mix(c2,c1,smoothstep(.12,.88,tint));
 c=mix(c,beadTint,1.-smoothstep(rad-aa,rad+aa,bead));
 c=mix(c,c3,1.-smoothstep(.0023-aa,.0023+aa,abs(bead-.72*rad)));
 float rim=min(abs(r-.456),abs(r-.466));
 c=mix(c,c2,1.-smoothstep(.002-aa,.002+aa,rim));
 float heart=(.069+.014*cos(8.*phi+2.*t));
 c=mix(c,c1,1.-smoothstep(heart-aa,heart+aa,r));
 float haloLine=min(abs(r-.1),min(abs(r-heart),abs(r-.037)));
 c=mix(c,c3,1.-smoothstep(.0022-aa,.0022+aa,haloLine));
 c=mix(c,c2,1.-smoothstep(.027-aa,.027+aa,r));
 gl_FragColor=vec4(clamp(c,0.,4.),1.);
}
