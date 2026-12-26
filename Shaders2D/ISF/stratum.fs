/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Generator"
  ],
  "CREDIT": "FrameSpace",
  "DESCRIPTION": "Nested topographic paper cuts with bevels and short shadows. Amount sets the number of layers.",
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
// FrameSpace • stratum • fragment pass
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
 
 float t=.24*T+.23*seed;
 vec2 z=p+.058*dir(t);
 z+=.067*vec2(sin(5.2*z.y+.76*t),cos(5.9*z.x-.52*t));
 z+=.146*tide(z*3.7+seed,.89*t);
 float h=.99-1.53*length(z)+.097*cos(z.x*7.+z.y*5.+t);
 float steps=6.+floor(K*11.);
 float band=h*steps;
 // The offset between a ledge and its shadow depends on the slope
 // toward the light. A lower ledge receives the cast shadow.
 vec2 grad=vec2(dFdx(band),dFdy(band));
 float aa=clamp(.64*(abs(grad.x)+abs(grad.y)),.0001,.49);
 float offset=dot(grad,vec2(-.56,-.83))*(.011*S/px.y);
 float f=fract(band);
 float base=floor(band)/steps;
 vec3 tone=ramp(.083+.86*base);
 vec3 nextTone=ramp(.083+.86*(base+1./steps));
 float shade=1.-smoothstep(0.,.087+max(offset,0.),1.-f);
 float highlight=1.-smoothstep(0.,.026+.12*max(-offset,0.)+aa,f);
 tone*=1.-shade*(.19+.43*smoothstep(.0,.36,offset));
 tone+=highlight*c3*.27;
 tone*=.96+.04*cos(27.*base);
 c=mix(tone,nextTone+.17*c3,smoothstep(1.-aa,1.,f));
 c+=.024*(hash(floor(u/px))-.5);
 gl_FragColor=vec4(clamp(c,0.,4.),1.);
}
