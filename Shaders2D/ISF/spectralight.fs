/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Stylize"
  ],
  "CREDIT": "FrameSpace",
  "DESCRIPTION": "Project focused rainbow caustics from height A onto a dark stage. Amount controls light power, scale sets focus and angle turns the slit.",
  "INPUTS": [
    {
      "NAME": "inputImage",
      "TYPE": "image"
    },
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
      "NAME": "fsHeight",
      "TYPE": "float",
      "MIN": 0,
      "MAX": 3,
      "DEFAULT": 1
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
// FrameSpace • spectralight • fragment pass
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
vec3 A(vec2 v){return IMG_NORM_PIXEL(inputImage,clamp(vec2(v.x,1.0-v.y),0.0,1.0)).rgb;}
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
 
 // Two principal curvatures of the relief control the fold caustics.
 // Use a finite aperture so a vanishing area never produces infinite light.
 float pitch=max(1.65*px.y,.009*clamp(S,.63,1.7));
 vec2 dx=vec2(pitch/metric.x,0.),dy=vec2(0.,pitch);
 float xp=V(u+dx),xm=V(u-dx),yp=V(u+dy),ym=V(u-dy);
 vec2 dh=vec2(xp-xm,yp-ym)*(.5/pitch);
 float hxy=.25*(V(u+dx+dy)+V(u-dx-dy)-V(u+dx-dy)-V(u-dx+dy));
 float hxx=xp+xm-2.*x,hyy=yp+ym-2.*x;
 float mean=.5*(hxx+hyy),delta=.5*(hxx-hyy);
 float rad=sqrt(delta*delta+hxy*hxy);
 float focus=depth*(.0032*min(2.7,S))/(pitch*pitch);
 vec2 curvature=clamp(vec2(mean-rad,mean+rad)*focus,-32.,32.);
 vec2 key=dir(ang+.43*sin(.28*T+seed));
 vec2 pos=(u-.5)*metric;
 float shiftXY=.47*dot(pos,key)+.17*sin(.41*T+seed);
 float line=.83*dot(dh,key)/sqrt(78.+dot(dh,dh))+shiftXY+.32*(x-.54);
 float width=.037+min(.12,.55*fwidth(line));
 float spread=.245+.21*smoothstep(0.,.32,x);
 float mask=smoothstep(.006,.12,x+.008*length(dh));
 
 vec3 weight=vec3(0.),sum=vec3(0.);
 for(int j=0;j<9;j++){
   float band=float(j)*.125;
   vec3 response=clamp(1.25-abs(vec3(band)-vec3(.103,.487,.89))*vec3(3.82,3.27,3.42),0.,1.);
   response.r+=.28*smoothstep(.8,1.,band);
   weight+=response;
   float shift=band*(.63+.37*band)-.45;

   float dist=(line+spread*shift)/width;
   float fan=exp(-dist*dist)*(.037/width);
   vec2 stretch=1.+curvature*(1.+.63*shift);
   vec2 focusBand=1./(vec2(1.)+stretch*stretch*107.);
   float caustic=focusBand.x+focusBand.y;
   sum+=response*(fan*(1.37+.42*caustic)+.91*caustic);
 }
 vec3 rays=sum/weight;
 c=.042*c0+(K*mask)*(2.78*rays+.046*c2*sat(x));
 gl_FragColor=vec4(clamp(c,0.,4.),1.);
}
